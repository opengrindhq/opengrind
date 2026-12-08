import OpenGrindCore

/// How dossier names appear in each language. Signatures use snake_case; Python keeps it,
/// the others call the camelCase form. This is the only place that converts, and the
/// harnesses receive the converted names in the spec, so they can never disagree.
enum Naming {
    /// `two_sum` → `twoSum`. A name without underscores is returned unchanged.
    static func camelCase(_ name: String) -> String {
        let parts = name.split(separator: "_", omittingEmptySubsequences: true)
        guard let first = parts.first else { return name }
        return String(first) + parts.dropFirst().map { $0.prefix(1).uppercased() + $0.dropFirst() }.joined()
    }

    static func member(_ name: String, in language: CodeLanguage) -> String {
        language == .python ? name : camelCase(name)
    }
}

extension ValueType {
    /// True if this type or any element type is `t`.
    func mentions(_ t: ValueType) -> Bool {
        if self == t { return true }
        if case .list(let element) = self { return element.mentions(t) }
        return false
    }

    var isList: Bool {
        if case .list = self { return true }
        return false
    }

    /// The kind this type is, or holds as its element.
    var kind: ValueType.Kind? {
        switch self {
        case .kind(let k): k
        case .list(let element): element.kind
        default: nil
        }
    }
}

extension Signature {
    /// Every parameter and return type in the signature.
    var allTypes: [ValueType] {
        switch self {
        case .function(let f):
            return f.params.map(\.type) + [f.returns]
        case .design(let d):
            return d.constructor.map(\.type) + d.methods.flatMap { $0.params.map(\.type) + [$0.returns] }
        }
    }

    func mentions(_ t: ValueType) -> Bool { allTypes.contains { $0.mentions(t) } }

    /// The kinds the harness has to define for this signature, in a fixed order.
    var kinds: [ValueType.Kind] {
        let used = Set(allTypes.compactMap(\.kind))
        return ValueType.Kind.allCases.filter(used.contains)
    }
}

/// Python type hints for starter code.
enum PythonTypes {
    static func annotation(_ t: ValueType) -> String {
        switch t {
        case .int, .long: "int"
        case .double: "float"
        case .bool: "bool"
        case .string, .char: "str"
        case .void: "None"
        case .list(let element): "List[\(annotation(element))]"
        case .listNode: "Optional[ListNode]"
        case .treeNode: "Optional[TreeNode]"
        case .kind(.readbuf): "List[str]"
        case .kind(let k): k.className == "Node" || k == .employee ? "Optional[\(k.className)]" : k.className
        }
    }
}

/// C++ spellings. The harness deduces types from the candidate's declarations, so these
/// only decide what the starter code suggests and how design-problem constructors are
/// called (constructor arguments are built from these types).
enum CppTypes {
    static func value(_ t: ValueType) -> String {
        switch t {
        case .int: "int"
        case .long: "long long"
        case .double: "double"
        case .bool: "bool"
        case .string: "string"
        case .char: "char"
        case .void: "void"
        case .list(let element): "vector<\(value(element))>"
        case .listNode: "ListNode*"
        case .treeNode: "TreeNode*"
        case .kind(.readbuf): "char*"
        case .kind(let k): k.className == "Node" || k == .employee ? "\(k.className)*" : k.className
        }
    }

    /// Lists and the API objects whose calls are counted are passed by non-const reference, as judges
    /// usually do; everything else by value.
    static func parameter(_ t: ValueType) -> String {
        switch t {
        case .list, .kind(.mountain), .kind(.master), .kind(.formula), .kind(.matrix), .kind(.pages), .kind(.reader), .kind(.sea),
             .kind(.gridmaster), .kind(.robot): value(t) + "&"
        default: value(t)
        }
    }
}

/// Java spellings for starter code. The harness converts arguments to whatever the
/// candidate declares (arrays or `List`s), so these are suggestions, chosen to match
/// what candidates are used to: arrays for inputs, arrays for flat primitive results,
/// `List`s for results that hold strings or nest.
enum JavaTypes {
    static func parameter(_ t: ValueType) -> String {
        switch t {
        case .int: "int"
        case .long: "long"
        case .double: "double"
        case .bool: "boolean"
        case .string: "String"
        case .char: "char"
        case .void: "void"
        case .list(let element): element.kind == nil ? parameter(element) + "[]" : "List<\(boxed(element))>"
        case .listNode: "ListNode"
        case .treeNode: "TreeNode"
        case .kind(.iterator): "Iterator<Integer>"
        case .kind(.readbuf): "char[]"
        case .kind(let k): k.className
        }
    }

    static func returnType(_ t: ValueType) -> String {
        guard case .list(let element) = t else { return parameter(t) }
        switch element {
        case .int, .long, .double, .bool, .char: return parameter(element) + "[]"
        default: return "List<\(boxed(element))>"
        }
    }

    static func boxed(_ t: ValueType) -> String {
        switch t {
        case .int: "Integer"
        case .long: "Long"
        case .double: "Double"
        case .bool: "Boolean"
        case .string: "String"
        case .char: "Character"
        case .void: "Void"
        case .list(let element): "List<\(boxed(element))>"
        case .listNode: "ListNode"
        case .treeNode: "TreeNode"
        case .kind: parameter(t)
        }
    }
}

/// JSDoc types for JavaScript starter code (the usual judge conventions, `character` included).
enum JavaScriptTypes {
    static func jsDoc(_ t: ValueType) -> String {
        switch t {
        case .int, .long, .double: "number"
        case .bool: "boolean"
        case .string: "string"
        case .char: "character"
        case .void: "void"
        case .list(let element): jsDoc(element) + "[]"
        case .listNode: "ListNode"
        case .treeNode: "TreeNode"
        case .kind(.readbuf): "character[]"
        case .kind(let k): k.className
        }
    }
}
