import com.sun.source.tree.ArrayAccessTree;
import com.sun.source.tree.AssignmentTree;
import com.sun.source.tree.BinaryTree;
import com.sun.source.tree.BlockTree;
import com.sun.source.tree.CatchTree;
import com.sun.source.tree.ClassTree;
import com.sun.source.tree.CompilationUnitTree;
import com.sun.source.tree.CompoundAssignmentTree;
import com.sun.source.tree.DoWhileLoopTree;
import com.sun.source.tree.EnhancedForLoopTree;
import com.sun.source.tree.ExpressionStatementTree;
import com.sun.source.tree.ExpressionTree;
import com.sun.source.tree.ForLoopTree;
import com.sun.source.tree.IdentifierTree;
import com.sun.source.tree.IfTree;
import com.sun.source.tree.LambdaExpressionTree;
import com.sun.source.tree.LineMap;
import com.sun.source.tree.MemberSelectTree;
import com.sun.source.tree.MethodInvocationTree;
import com.sun.source.tree.MethodTree;
import com.sun.source.tree.NewArrayTree;
import com.sun.source.tree.ParenthesizedTree;
import com.sun.source.tree.StatementTree;
import com.sun.source.tree.SwitchTree;
import com.sun.source.tree.Tree;
import com.sun.source.tree.UnaryTree;
import com.sun.source.tree.VariableTree;
import com.sun.source.tree.WhileLoopTree;
import com.sun.source.util.SourcePositions;
import com.sun.source.util.TreeScanner;
import java.util.ArrayList;
import java.util.Collections;
import java.util.HashMap;
import java.util.HashSet;
import java.util.IdentityHashMap;
import java.util.LinkedHashMap;
import java.util.LinkedHashSet;
import java.util.List;
import java.util.Map;
import java.util.Set;

/**
 * What the learner's code says, read with javac's own tree API (com.sun.source.tree): for each method, the lines that start a
 * statement (the only lines a frame stands on), its loops in the order written with their bodies' lines, the places each line
 * stores and reads, where each local variable lives, and the method's roles (formats/trace.schema.json), by recorder.py's rules
 * applied to Java's words: L[v] and L.get(v) are a subscript, a for loop up to L.length or L.size() walks L's positions.
 * Lambda bodies and nested classes are not a method's own code: a lambda is no call, and a class's methods are methods of their own.
 */
final class RecorderCode {
    static final Set<String> TAKES_OFF = Set.of("pop", "poll", "pollFirst", "pollLast", "removeFirst", "removeLast", "remove");
    static final Set<String> PUTS_IN = Set.of("add", "offer", "push", "addLast", "addFirst", "offerLast", "offerFirst", "put");

    /** One method's own code. */
    static final class MethodCode {
        final String name;
        final int first, last;              // the lines the method's declaration spans
        final Set<Integer> statements = new HashSet<>();
        final List<int[]> loops = new ArrayList<>();     // [head, first body line, last body line], in the order written
        final Map<Integer, List<Store>> stores = new HashMap<>();
        final Map<Integer, List<ExpressionTree>> reads = new HashMap<>();
        final List<Decl> decls = new ArrayList<>();
        Map<String, Object> roles = new LinkedHashMap<>();

        MethodCode(String name, int first, int last) { this.name = name; this.first = first; this.last = last; }
    }

    /** A place a line writes: a name, or the place an expression stands for. */
    record Store(ExpressionTree target, String name, boolean loop) {}

    /** A local variable's declaration: where it starts and the last line of the statement or block it lives in. */
    record Decl(String name, long pos, int line, int end) {}

    final List<MethodCode> methods = new ArrayList<>();
    private final CompilationUnitTree unit;
    private final SourcePositions positions;
    private final LineMap lines;

    RecorderCode(CompilationUnitTree unit, SourcePositions positions) {
        this.unit = unit;
        this.positions = positions;
        this.lines = unit.getLineMap();
        new TreeScanner<Void, Void>() {
            @Override
            public Void visitMethod(MethodTree m, Void v) {
                if (m.getBody() != null) analyse(m);
                return super.visitMethod(m, v);
            }
        }.scan(unit, null);
    }

    int line(Tree t) { return (int) lines.getLineNumber(positions.getStartPosition(unit, t)); }

    int endLine(Tree t) {
        long end = positions.getEndPosition(unit, t);
        return end <= 0 ? line(t) : (int) lines.getLineNumber(end - 1);
    }

    long pos(Tree t) { return positions.getStartPosition(unit, t); }

    /** The method whose code holds this line, by name: the innermost declaration of that name that spans it. */
    MethodCode method(String name, int line) {
        MethodCode best = null;
        for (MethodCode m : methods) {
            if (m.name.equals(name) && m.first <= line && line <= m.last && (best == null || m.first >= best.first)) best = m;
        }
        return best;
    }

    // ------------------------------------------------------------------ one method

    private void analyse(MethodTree method) {
        MethodCode code = new MethodCode(method.getName().toString(), line(method), endLine(method));
        methods.add(code);
        // The method's own nodes, with each node's parent, in the order written: lambda bodies and classes left out.
        List<Tree> own = new ArrayList<>();
        Map<Tree, Tree> parent = new IdentityHashMap<>();
        Map<Tree, Tree> scope = new IdentityHashMap<>();   // a local's declaration -> the statement or block it lives in
        new TreeScanner<Void, Tree>() {
            @Override
            public Void scan(Tree t, Tree up) {
                if (t == null) return null;
                if (t instanceof ClassTree) return null;
                if (t instanceof LambdaExpressionTree) return null;
                parent.put(t, up);
                own.add(t);
                return super.scan(t, t);
            }

            @Override
            public Void scan(Iterable<? extends Tree> ts, Tree up) {
                if (ts != null) for (Tree t : ts) scan(t, up);
                return null;
            }
        }.scan(method.getBody(), method);
        for (VariableTree p : method.getParameters()) parent.put(p, method);

        for (Tree t : own) {
            if (t instanceof StatementTree && !(t instanceof BlockTree)) code.statements.add(line(t));
            if (t instanceof CatchTree c) code.statements.add(line(c.getParameter()));
            if (t instanceof ForLoopTree f) {
                if (f.getCondition() != null) code.statements.add(line(f.getCondition()));
                for (Tree u : f.getUpdate()) code.statements.add(line(u));
            }
            if (t instanceof WhileLoopTree w) code.statements.add(line(w.getCondition()));
            if (t instanceof DoWhileLoopTree d) code.statements.add(line(d.getCondition()));
            if (t instanceof IfTree i) code.statements.add(line(i.getCondition()));
            if (t instanceof SwitchTree s) code.statements.add(line(s.getExpression()));
        }

        // Loops, in the order written.
        List<Tree> loops = new ArrayList<>();
        for (Tree t : own) {
            if (t instanceof ForLoopTree || t instanceof EnhancedForLoopTree || t instanceof WhileLoopTree || t instanceof DoWhileLoopTree) loops.add(t);
        }
        loops.sort((a, b) -> Long.compare(pos(a), pos(b)));
        for (Tree t : loops) {
            StatementTree body;
            int head;
            if (t instanceof ForLoopTree f) { body = f.getStatement(); head = line(f); }
            else if (t instanceof EnhancedForLoopTree f) { body = f.getStatement(); head = line(f); }
            else if (t instanceof WhileLoopTree w) { body = w.getStatement(); head = line(w); }
            else { DoWhileLoopTree d = (DoWhileLoopTree) t; body = d.getStatement(); head = line(d.getCondition()); }
            List<? extends StatementTree> stmts = body instanceof BlockTree b ? b.getStatements() : List.of(body);
            if (stmts.isEmpty()) { code.loops.add(new int[] {head, -1, -2}); continue; }
            int last = 0;
            for (StatementTree s : stmts) last = Math.max(last, endLine(s));
            code.loops.add(new int[] {head, line(stmts.get(0)), last});
        }

        // Where each local lives: from its declaration to the end of the statement or block that holds it; one declared in a
        // loop lives as long as the loop runs, as a Python variable would from one pass to the next.
        for (Tree t : own) {
            if (!(t instanceof VariableTree v)) continue;
            Tree loop = parent.get(t);
            while (loop != null && loop != method && !(loop instanceof ForLoopTree || loop instanceof EnhancedForLoopTree
                    || loop instanceof WhileLoopTree || loop instanceof DoWhileLoopTree)) loop = parent.get(loop);
            Tree home = parent.get(t);
            if (loop != null && loop != method) code.decls.add(new Decl(v.getName().toString(), pos(v), line(loop), endLine(loop)));
            else code.decls.add(new Decl(v.getName().toString(), pos(v), line(v), home == null ? code.last : endLine(home)));
        }
        for (VariableTree p : method.getParameters()) code.decls.add(new Decl(p.getName().toString(), pos(p), line(p), code.last));

        // What each line stores and reads.
        Set<Tree> targets = Collections.newSetFromMap(new IdentityHashMap<>());
        for (Tree t : own) {
            ExpressionTree target = null;
            if (t instanceof VariableTree v && v.getInitializer() != null && !(parent.get(t) instanceof EnhancedForLoopTree)) {
                store(code, line(v), new Store(null, v.getName().toString(), false));
            } else if (t instanceof EnhancedForLoopTree f) {
                store(code, line(f), new Store(null, f.getVariable().getName().toString(), true));
            } else if (t instanceof AssignmentTree a) {
                target = a.getVariable();
            } else if (t instanceof CompoundAssignmentTree a) {
                target = a.getVariable();
            } else if (t instanceof UnaryTree u && (u.getKind() == Tree.Kind.POSTFIX_INCREMENT || u.getKind() == Tree.Kind.PREFIX_INCREMENT
                    || u.getKind() == Tree.Kind.POSTFIX_DECREMENT || u.getKind() == Tree.Kind.PREFIX_DECREMENT)) {
                target = u.getExpression();
            } else if (t instanceof MethodInvocationTree call && call.getMethodSelect() instanceof MemberSelectTree sel
                    && call.getArguments().size() == 2 && Set.of("put", "set").contains(sel.getIdentifier().toString())) {
                store(code, line(t), new Store((ExpressionTree) t, null, false));
            }
            if (target != null) {
                target = strip(target);
                targets.add(target);
                if (target instanceof IdentifierTree || target instanceof ArrayAccessTree || target instanceof MemberSelectTree) {
                    store(code, line(target), new Store(target, null, false));
                }
            }
        }
        for (Tree t : own) {
            if (!(t instanceof IdentifierTree || t instanceof ArrayAccessTree || t instanceof MemberSelectTree || isGet(t) || isSize(t))) continue;
            if (targets.contains(t)) continue;
            Tree up = parent.get(t);
            while (up instanceof ParenthesizedTree) up = parent.get(up);
            if (up instanceof ArrayAccessTree a && a.getExpression() == t) continue;          // only passed through
            if (up instanceof MemberSelectTree m && m.getExpression() == t) {
                Tree upper = parent.get(up);
                if (!(isSize(upper) || "length".equals(m.getIdentifier().toString()))) continue;
            }
            if (up instanceof MethodInvocationTree c && c.getMethodSelect() == t) continue;  // the method called
            if (t instanceof MemberSelectTree m && parent.get(t) instanceof MethodInvocationTree c && c.getMethodSelect() == t) continue;
            if (t instanceof MemberSelectTree m && "length".equals(m.getIdentifier().toString())) continue;
            if (isSize(t)) continue;   // its receiver is the read
            code.reads.computeIfAbsent(line(t), k -> new ArrayList<>()).add((ExpressionTree) t);
        }
        code.roles = roles(own, parent);
    }

    private static void store(MethodCode code, int line, Store s) {
        code.stores.computeIfAbsent(line, k -> new ArrayList<>()).add(s);
    }

    static ExpressionTree strip(ExpressionTree e) {
        while (e instanceof ParenthesizedTree p) e = p.getExpression();
        return e;
    }

    /** L.get(i): a subscript read. */
    static boolean isGet(Tree t) {
        return t instanceof MethodInvocationTree c && c.getArguments().size() == 1 && c.getMethodSelect() instanceof MemberSelectTree m
            && m.getIdentifier().contentEquals("get");
    }

    /** L.size(), L.isEmpty(), s.length(): a read of L. */
    static boolean isSize(Tree t) {
        return t instanceof MethodInvocationTree c && c.getArguments().isEmpty() && c.getMethodSelect() instanceof MemberSelectTree m
            && Set.of("size", "isEmpty", "length").contains(m.getIdentifier().toString());
    }

    static String name(Tree t) {
        t = t instanceof ExpressionTree e ? strip(e) : t;
        return t instanceof IdentifierTree i ? i.getName().toString() : null;
    }

    /** The receiver's name of name.method(...). */
    static String receiver(MethodInvocationTree c) {
        return c.getMethodSelect() instanceof MemberSelectTree m ? name(m.getExpression()) : null;
    }

    static String called(MethodInvocationTree c) {
        return c.getMethodSelect() instanceof MemberSelectTree m ? m.getIdentifier().toString() : null;
    }

    // ------------------------------------------------------------------ roles, recorder.py's roles_of on Java's words

    /** (S, k) when this expression is S[k] or S.get(k) with S a bare name. */
    private static String[] subscript(Tree t) {
        t = t instanceof ExpressionTree e ? strip(e) : t;
        if (t instanceof ArrayAccessTree a && name(a.getExpression()) != null) return new String[] {name(a.getExpression()), null};
        if (isGet(t) && receiver((MethodInvocationTree) t) != null) return new String[] {receiver((MethodInvocationTree) t), null};
        return null;
    }

    private static ExpressionTree index(Tree t) {
        t = t instanceof ExpressionTree e ? strip(e) : t;
        if (t instanceof ArrayAccessTree a) return a.getIndex();
        return ((MethodInvocationTree) t).getArguments().get(0);
    }

    private static ExpressionTree base(Tree t) {
        t = t instanceof ExpressionTree e ? strip(e) : t;
        if (t instanceof ArrayAccessTree a) return a.getExpression();
        return ((MemberSelectTree) ((MethodInvocationTree) t).getMethodSelect()).getExpression();
    }

    /** S, when this expression is an item of the variable S: S[k], S.get(k), S.pop(), S.poll() and the like. */
    private static String itemSource(Tree t) {
        t = t instanceof ExpressionTree e ? strip(e) : t;
        String[] s = subscript(t);
        if (s != null) return s[0];
        if (t instanceof MethodInvocationTree c && c.getArguments().isEmpty() && TAKES_OFF.contains(String.valueOf(called(c)))) return receiver(c);
        return null;
    }

    /** (a, b) when the expression is new int[]{a, b} of two bare names. */
    private static String pair(Tree t) {
        t = t instanceof ExpressionTree e ? strip(e) : t;
        if (t instanceof NewArrayTree n && n.getInitializers() != null && n.getInitializers().size() == 2
                && name(n.getInitializers().get(0)) != null && name(n.getInitializers().get(1)) != null) {
            return name(n.getInitializers().get(0)) + "\u0000" + name(n.getInitializers().get(1));
        }
        return null;
    }

    private Map<String, Object> roles(List<Tree> nodes, Map<Tree, Tree> parent) {
        Map<String, List<String>> index = new LinkedHashMap<>(), positions = new LinkedHashMap<>();
        List<List<String>> cell = new ArrayList<>();
        Set<Tree> inner = Collections.newSetFromMap(new IdentityHashMap<>());
        for (Tree n : nodes) {
            if (subscript(n) != null) {
                ExpressionTree b = strip(base(n));
                if (subscript(b) != null) inner.add(b);
            }
        }
        Map<String, String> bound = new HashMap<>();
        Map<String, Set<String>> put = new HashMap<>(), putPair = new HashMap<>();
        for (Tree n : nodes) {
            String[] s = subscript(n);
            if (s != null && name(index(n)) != null && !inner.contains(n)) add(index, name(index(n)), s[0]);
            if (n instanceof ForLoopTree f && f.getCondition() instanceof BinaryTree c
                    && (c.getKind() == Tree.Kind.LESS_THAN || c.getKind() == Tree.Kind.LESS_THAN_EQUAL) && name(c.getLeftOperand()) != null) {
                ExpressionTree r = strip(c.getRightOperand());
                if (r instanceof BinaryTree b && (b.getKind() == Tree.Kind.MINUS || b.getKind() == Tree.Kind.PLUS)) r = strip(b.getLeftOperand());
                String list = null;
                if (r instanceof MemberSelectTree m && m.getIdentifier().contentEquals("length")) list = name(m.getExpression());
                if (r instanceof MethodInvocationTree call && isSize(call) && !"isEmpty".equals(called(call))) list = receiver(call);
                if (list != null) add(index, name(c.getLeftOperand()), list);
            }
            if (n instanceof EnhancedForLoopTree f && name(f.getExpression()) != null) bound.put(f.getVariable().getName().toString(), name(f.getExpression()));
            if (n instanceof VariableTree v && v.getInitializer() != null && itemSource(v.getInitializer()) != null) {
                bound.put(v.getName().toString(), itemSource(v.getInitializer()));
            }
            if (n instanceof AssignmentTree a && name(a.getVariable()) != null && itemSource(a.getExpression()) != null) {
                bound.put(name(a.getVariable()), itemSource(a.getExpression()));
            }
            String into = null;
            Tree what = null;
            if (n instanceof MethodInvocationTree c && PUTS_IN.contains(String.valueOf(called(c))) && receiver(c) != null && !c.getArguments().isEmpty()) {
                into = receiver(c);
                what = c.getArguments().get(0);
            } else if (n instanceof AssignmentTree a && strip(a.getVariable()) instanceof ArrayAccessTree acc && name(acc.getExpression()) != null) {
                into = name(acc.getExpression());
                what = acc.getIndex();
            }
            if (into != null) {
                if (name(what) != null) put.computeIfAbsent(into, k -> new HashSet<>()).add(name(what));
                else if (pair(what) != null) putPair.computeIfAbsent(into, k -> new HashSet<>()).add(pair(what));
            }
        }
        for (Tree n : nodes) {
            if (subscript(n) == null) continue;
            ExpressionTree b = strip(base(n));
            if (name(b) != null) {   // L[...]
                String list = name(b);
                Tree e = strip(index(n));
                String s = itemSource(e);
                if (s != null) add(positions, s, list);
                String k = name(e);
                if (k != null) {
                    for (Map.Entry<String, Set<String>> p : put.entrySet()) if (p.getValue().contains(k)) add(positions, p.getKey(), list);
                    if (bound.containsKey(k)) add(positions, bound.get(k), list);
                }
            } else if (subscript(b) != null && name(base(b)) != null) {   // L[a][b]
                String list = name(base(b));
                String a1 = name(index(b)), b1 = name(index(n));
                if (a1 != null && b1 != null) {
                    List<String> c = List.of(a1, b1, list);
                    if (!cell.contains(c)) cell.add(c);
                    for (Map.Entry<String, Set<String>> p : putPair.entrySet()) {
                        if (p.getValue().contains(a1 + "\u0000" + b1)) add(positions, p.getKey(), list);
                    }
                    if (bound.containsKey(a1) && bound.containsKey(b1) && bound.get(a1).equals(bound.get(b1))) add(positions, bound.get(a1), list);
                }
            }
        }
        Map<String, Object> out = new LinkedHashMap<>();
        if (!index.isEmpty()) out.put("index", cap(index));
        if (!cell.isEmpty()) out.put("cell", new ArrayList<>(cell.subList(0, Math.min(16, cell.size()))));
        if (!positions.isEmpty()) out.put("positions", cap(positions));
        return out;
    }

    private static void add(Map<String, List<String>> table, String key, String value) {
        if (key.equals(value)) return;
        List<String> l = table.computeIfAbsent(key, k -> new ArrayList<>());
        if (!l.contains(value)) l.add(value);
    }

    private static Map<String, Object> cap(Map<String, List<String>> table) {
        Map<String, Object> out = new LinkedHashMap<>();
        for (Map.Entry<String, List<String>> e : table.entrySet()) {
            if (out.size() >= 16) break;
            out.put(e.getKey(), new ArrayList<>(e.getValue().subList(0, Math.min(16, e.getValue().size()))));
        }
        return out;
    }
}
