using System.Text.RegularExpressions;

namespace Data_Dictionary_Generator
{
  public class Line_Count_Result
  {
    public int Total
    {
      get; set;
    }
    public int Code
    {
      get; set;
    }   // non-blank, non-comment
    public int Comment
    {
      get; set;
    }   // lines that are purely comments
    public int Blank
    {
      get; set;
    }   // empty / whitespace only
    public int Mixed
    {
      get; set;
    }   // code + inline comment on same line
    public double Comment_Ratio => Total > 0
        ? Math.Round ( (double) ( Comment + Mixed ) / Total * 100, 1 ) : 0;
  }

  public class Halstead_Result
  {
    public int Distinct_Operators
    {
      get; set;
    }   // n1
    public int Distinct_Operands
    {
      get; set;
    }   // n2
    public int Total_Operators
    {
      get; set;
    }   // N1
    public int Total_Operands
    {
      get; set;
    }   // N2
    public double Vocabulary => Distinct_Operators + Distinct_Operands;
    public double Length => Total_Operators + Total_Operands;
    public double Volume => Length > 0 && Vocabulary > 1
        ? Math.Round ( Length * Math.Log2 ( Vocabulary ), 1 ) : 0;
    public double Difficulty => Distinct_Operands > 0
        ? Math.Round ( (double) Distinct_Operators / 2 * Total_Operands / Distinct_Operands, 1 ) : 0;
    public double Effort => Math.Round ( Difficulty * Volume, 0 );
  }  // ← Halstead_Result ends here


  public static class Code_Metrics
  {
    // ── Complexity ────────────────────────────────────────────────────────
    static readonly Regex _Decision_Pattern = new Regex (
        @"\b(if|else\s+if|for|foreach|while|case|catch|&&|\|\||\?)\b",
        RegexOptions.Multiline | RegexOptions.Compiled );

    // ── Line Classification ───────────────────────────────────────────────
    static readonly Regex _Doc_Comment_Line = new Regex (
        @"^\s*///.*$",
        RegexOptions.Multiline | RegexOptions.Compiled );

    static readonly Regex _Single_Comment_Line = new Regex (
        @"^\s*//.*$",
        RegexOptions.Multiline | RegexOptions.Compiled );

    static readonly Regex _Block_Comment_Line = new Regex (
        @"^\s*/\*[\s\S]*?\*/\s*$",
        RegexOptions.Multiline | RegexOptions.Compiled );

    static readonly Regex _Mixed_Comment_Line = new Regex (
        @"^\s*\S.*?//.*$",
        RegexOptions.Multiline | RegexOptions.Compiled );

    static readonly Regex _Blank_Line = new Regex (
        @"^\s*$",
        RegexOptions.Multiline | RegexOptions.Compiled );

    static readonly Regex _Ternary_Pattern = new Regex (
        @"\?(?![.\[])",
        RegexOptions.Multiline | RegexOptions.Compiled );

    static readonly Regex _Operator_Pattern = new Regex (
        @"(\+\+|--|==|!=|<=|>=|&&|\|\||<<|>>|\+=|-=|\*=|/=|%=|[+\-*/%=<>!&|^~?:,])",
        RegexOptions.Compiled );

    static readonly Regex _Operand_Pattern = new Regex (
        @"\b([a-zA-Z_]\w*|\d+\.?\d*)\b",
        RegexOptions.Compiled );

    static readonly HashSet<string> _Keywords = new HashSet<string> {
        "if","else","for","foreach","while","do","switch","case","break",
        "continue","return","new","null","true","false","var","this","base",
        "static","public","private","protected","internal","void","int",
        "string","bool","double","float","long","char","byte","class","struct"
    };

    // ── Line Counts ───────────────────────────────────────────────────────
    public static Line_Count_Result Count_Lines ( string Body )
    {
      var Result = new Line_Count_Result ( );

      Result.Total = Body.Split ( '\n' ).Length;
      Result.Blank = _Blank_Line.Matches ( Body ).Count;

      int Doc = _Doc_Comment_Line.Matches ( Body ).Count;
      int Single = _Single_Comment_Line.Matches ( Body ).Count - Doc;
      int Block = _Block_Comment_Line.Matches ( Body ).Count;
      Result.Comment = Doc + Single + Block;
      Result.Mixed = _Mixed_Comment_Line.Matches ( Body ).Count;
      Result.Code = Math.Max ( 0, Result.Total - Result.Blank
                                                  - Result.Comment
                                                  - Result.Mixed );
      return Result;
    }

    // ── Complexity ────────────────────────────────────────────────────────
    public static int Get_Cyclomatic_Complexity ( string Method_Body )
    {
      return 1 + _Decision_Pattern.Matches ( Method_Body ).Count;
    }

    // ── Nesting ───────────────────────────────────────────────────────────
    public static int Get_Nesting_Depth ( string Method_Body )
    {
      int Max_Depth = 0, Current = 0;
      foreach ( char C in Method_Body )
      {
        if ( C == '{' )
          Max_Depth = Math.Max ( Max_Depth, ++Current );
        else if ( C == '}' )
          Current--;
      }
      return Max_Depth;
    }

    // ── Halstead Metrics ──────────────────────────────────────────────────
    public static Halstead_Result Get_Halstead ( string Body )
    {
      var Ops = new Dictionary<string, int> ( );
      var Opds = new Dictionary<string, int> ( );

      foreach ( Match M in _Operator_Pattern.Matches ( Body ) )
      {
        var Op = M.Value;
        Ops [ Op ] = Ops.TryGetValue ( Op, out int V ) ? V + 1 : 1;
      }

      foreach ( Match M in _Operand_Pattern.Matches ( Body ) )
      {
        var Word = M.Value;
        if ( _Keywords.Contains ( Word ) )
          continue;
        Opds [ Word ] = Opds.TryGetValue ( Word, out int V ) ? V + 1 : 1;
      }

      return new Halstead_Result
      {
        Distinct_Operators = Ops.Count,
        Distinct_Operands = Opds.Count,
        Total_Operators = Ops.Values.Sum ( ),
        Total_Operands = Opds.Values.Sum ( )
      };
    }

    // ── Maintainability Index ─────────────────────────────────────────────
    public static int Get_Maintainability_Index (
        double Halstead_Volume,
        int Cyclomatic,
        int Lines_Of_Code )
    {
      if ( Lines_Of_Code <= 0 )
        return 100;
      double HV = Halstead_Volume > 0 ? Math.Log ( Halstead_Volume ) : 0;
      double LOC = Math.Log ( Math.Max ( 1, Lines_Of_Code ) );
      double MI = 171 - 5.2 * HV - 0.23 * Cyclomatic - 16.2 * LOC;
      return (int) Math.Clamp ( MI / 171 * 100, 0, 100 );
    }

    // ── Ratings ───────────────────────────────────────────────────────────
    public static string Rate_Param_Count ( int Count ) => Count switch
    {
      <= 3 => "Good",
      <= 5 => "Acceptable",
      <= 7 => "Too Many — consider refactor",
      _ => "Excessive"
    };

    public static string Rate_Complexity ( int Score ) => Score switch
    {
      <= 5 => "Simple",
      <= 10 => "Moderate",
      <= 20 => "Complex",
      _ => "Very Complex — refactor"
    };

    public static string Rate_Maintainability ( int MI ) => MI switch
    {
      >= 85 => "Highly Maintainable",
      >= 65 => "Maintainable",
      >= 40 => "Difficult",
      _ => "Hard to Maintain"
    };

    public static string Rate_Line_Count ( int Lines ) => Lines switch
    {
      <= 20 => "Concise",
      <= 50 => "Reasonable",
      <= 100 => "Long",
      _ => "Too Long — consider splitting"
    };
  }
}
