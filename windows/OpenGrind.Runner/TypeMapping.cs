using System.Globalization;
using OpenGrind.Core;
using ValueType = OpenGrind.Core.ValueType;

namespace OpenGrind.Runner;

/// How dossier names appear in each language. Signatures use snake_case; Python keeps it,
/// the others call the camelCase form. This is the only place that converts, and the
/// harnesses receive the converted names in the spec, so they can never disagree.
internal static class Naming
{
    /// `two_sum` → `twoSum`. A name without underscores is returned unchanged.
    internal static string CamelCase(string name)
    {
        var parts = name.Split('_', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0) return name;
        return parts[0] + string.Concat(parts.Skip(1).Select(Capitalized));
    }

    /// `prefix(1).uppercased() + dropFirst()`: the first text element in capitals.
    private static string Capitalized(string part)
    {
        var first = StringInfo.GetNextTextElementLength(part);
        return part[..first].ToUpperInvariant() + part[first..];
    }

    internal static string Member(string name, CodeLanguage language) =>
        language == CodeLanguage.Python ? name : CamelCase(name);
}

internal static class TypeMappingExtensions
{
    extension(ValueType self)
    {
        /// True if this type or any element type is `t`.
        internal bool Mentions(ValueType t)
        {
            if (self == t) return true;
            if (self is ValueType.List list) return list.Value.Mentions(t);
            return false;
        }

        internal bool IsList => self is ValueType.List;

        /// The kind this type is, or holds as its element. (Swift's `kind`; `ValueType.Kind` is a case here, so the property is
        /// `HeldKind`.)
        internal ValueType.KindType? HeldKind => self switch
        {
            ValueType.Kind k => k.Value,
            ValueType.List list => list.Value.HeldKind,
            _ => null,
        };
    }

    extension(Signature self)
    {
        /// Every parameter and return type in the signature.
        internal List<ValueType> AllTypes => self switch
        {
            Signature.Function f => [.. f.Value.Params.Select(p => p.Type), f.Value.Returns],
            Signature.Design d =>
            [
                .. d.Value.Constructor.Select(p => p.Type),
                .. d.Value.Methods.SelectMany(m => m.Params.Select(p => p.Type).Append(m.Returns)),
            ],
            _ => throw new InvalidOperationException(),
        };

        internal bool Mentions(ValueType t) => self.AllTypes.Any(x => x.Mentions(t));

        /// The kinds the harness has to define for this signature, in a fixed order.
        internal List<ValueType.KindType> Kinds
        {
            get
            {
                var used = self.AllTypes.Select(t => t.HeldKind).OfType<ValueType.KindType>().ToHashSet();
                return Enum.GetValues<ValueType.KindType>().Where(used.Contains).ToList();
            }
        }
    }
}

/// Python type hints for starter code.
internal static class PythonTypes
{
    internal static string Annotation(ValueType t) => t switch
    {
        ValueType.Int or ValueType.Long => "int",
        ValueType.Double => "float",
        ValueType.Bool => "bool",
        ValueType.String or ValueType.Char => "str",
        ValueType.Void => "None",
        ValueType.List list => $"List[{Annotation(list.Value)}]",
        ValueType.ListNode => "Optional[ListNode]",
        ValueType.TreeNode => "Optional[TreeNode]",
        ValueType.Kind { Value: ValueType.KindType.Readbuf } => "List[str]",
        ValueType.Kind k => k.Value.ClassName == "Node" || k.Value == ValueType.KindType.Employee ? $"Optional[{k.Value.ClassName}]" : k.Value.ClassName,
        _ => throw new InvalidOperationException(),
    };
}

/// C++ spellings. The harness deduces types from the candidate's declarations, so these
/// only decide what the starter code suggests and how design-problem constructors are
/// called (constructor arguments are built from these types).
internal static class CppTypes
{
    internal static string Value(ValueType t) => t switch
    {
        ValueType.Int => "int",
        ValueType.Long => "long long",
        ValueType.Double => "double",
        ValueType.Bool => "bool",
        ValueType.String => "string",
        ValueType.Char => "char",
        ValueType.Void => "void",
        ValueType.List list => $"vector<{Value(list.Value)}>",
        ValueType.ListNode => "ListNode*",
        ValueType.TreeNode => "TreeNode*",
        ValueType.Kind { Value: ValueType.KindType.Readbuf } => "char*",
        ValueType.Kind k => k.Value.ClassName == "Node" || k.Value == ValueType.KindType.Employee ? $"{k.Value.ClassName}*" : k.Value.ClassName,
        _ => throw new InvalidOperationException(),
    };

    /// Lists and the API objects whose calls are counted are passed by non-const reference, as judges
    /// usually do; everything else by value.
    internal static string Parameter(ValueType t) => t switch
    {
        ValueType.List
            or ValueType.Kind { Value: ValueType.KindType.Mountain or ValueType.KindType.Master or ValueType.KindType.Formula
                or ValueType.KindType.Matrix or ValueType.KindType.Pages or ValueType.KindType.Reader or ValueType.KindType.Sea
                or ValueType.KindType.Gridmaster or ValueType.KindType.Robot } => Value(t) + "&",
        _ => Value(t),
    };
}

/// Java spellings for starter code. The harness converts arguments to whatever the
/// candidate declares (arrays or `List`s), so these are suggestions, chosen to match
/// what candidates are used to: arrays for inputs, arrays for flat primitive results,
/// `List`s for results that hold strings or nest.
internal static class JavaTypes
{
    internal static string Parameter(ValueType t) => t switch
    {
        ValueType.Int => "int",
        ValueType.Long => "long",
        ValueType.Double => "double",
        ValueType.Bool => "boolean",
        ValueType.String => "String",
        ValueType.Char => "char",
        ValueType.Void => "void",
        ValueType.List list => list.Value.HeldKind is null ? Parameter(list.Value) + "[]" : $"List<{Boxed(list.Value)}>",
        ValueType.ListNode => "ListNode",
        ValueType.TreeNode => "TreeNode",
        ValueType.Kind { Value: ValueType.KindType.Iterator } => "Iterator<Integer>",
        ValueType.Kind { Value: ValueType.KindType.Readbuf } => "char[]",
        ValueType.Kind k => k.Value.ClassName,
        _ => throw new InvalidOperationException(),
    };

    internal static string ReturnType(ValueType t)
    {
        if (t is not ValueType.List list) return Parameter(t);
        return list.Value switch
        {
            ValueType.Int or ValueType.Long or ValueType.Double or ValueType.Bool or ValueType.Char => Parameter(list.Value) + "[]",
            _ => $"List<{Boxed(list.Value)}>",
        };
    }

    internal static string Boxed(ValueType t) => t switch
    {
        ValueType.Int => "Integer",
        ValueType.Long => "Long",
        ValueType.Double => "Double",
        ValueType.Bool => "Boolean",
        ValueType.String => "String",
        ValueType.Char => "Character",
        ValueType.Void => "Void",
        ValueType.List list => $"List<{Boxed(list.Value)}>",
        ValueType.ListNode => "ListNode",
        ValueType.TreeNode => "TreeNode",
        ValueType.Kind => Parameter(t),
        _ => throw new InvalidOperationException(),
    };
}

/// JSDoc types for JavaScript starter code (the usual judge conventions, `character` included).
internal static class JavaScriptTypes
{
    internal static string JsDoc(ValueType t) => t switch
    {
        ValueType.Int or ValueType.Long or ValueType.Double => "number",
        ValueType.Bool => "boolean",
        ValueType.String => "string",
        ValueType.Char => "character",
        ValueType.Void => "void",
        ValueType.List list => JsDoc(list.Value) + "[]",
        ValueType.ListNode => "ListNode",
        ValueType.TreeNode => "TreeNode",
        ValueType.Kind { Value: ValueType.KindType.Readbuf } => "character[]",
        ValueType.Kind k => k.Value.ClassName,
        _ => throw new InvalidOperationException(),
    };
}
