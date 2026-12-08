import java.io.ByteArrayOutputStream;
import java.io.FileOutputStream;
import java.io.IOException;
import java.io.OutputStream;
import java.io.PrintStream;
import java.io.PrintWriter;
import java.io.StringWriter;
import java.lang.reflect.Array;
import java.lang.reflect.Constructor;
import java.lang.reflect.Field;
import java.lang.reflect.GenericArrayType;
import java.lang.reflect.InvocationTargetException;
import java.lang.reflect.Method;
import java.lang.reflect.Modifier;
import java.lang.reflect.ParameterizedType;
import java.lang.reflect.Type;
import java.lang.reflect.WildcardType;
import java.nio.charset.StandardCharsets;
import java.nio.file.Files;
import java.nio.file.Paths;
import java.util.ArrayDeque;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.Collection;
import java.util.Collections;
import java.util.Deque;
import java.util.HashMap;
import java.util.HashSet;
import java.util.IdentityHashMap;
import java.util.Iterator;
import java.util.LinkedHashMap;
import java.util.LinkedList;
import java.util.List;
import java.util.Map;
import java.util.NoSuchElementException;
import java.util.Queue;
import java.util.Random;
import java.util.Set;
import java.util.TreeSet;
import java.util.function.BiConsumer;
import java.util.function.Function;
import java.util.regex.Matcher;
import java.util.regex.Pattern;

/**
 * OpenGrind test harness for Java solutions.
 *
 * <p>Used verbatim for every problem: everything problem-specific comes from the spec file,
 * and the candidate's methods are found and called by reflection. Because arguments are
 * converted to the parameter types the candidate actually declared, {@code int[]} and
 * {@code List<Integer>} (or {@code int[][]} and {@code List<List<Integer>>}) both work.
 * Protocol (shared by every language, see docs/mac/modules/runner.md):
 *
 * <pre>java OpenGrindHarness spec.json results.jsonl START</pre>
 *
 * <p>Results go to the results file as JSON lines, never to stdout, so whatever the
 * candidate prints cannot corrupt them. Written for Java 11 so older JDKs work.
 *
 * <p>The kinds (graph nodes, nested integers, a mountain array, a provided
 * isBadVersion ...) are classes in Harness/kinds/, copied in only for a question that uses
 * them, so this file reaches them by reflection and never by name.
 */
public final class OpenGrindHarness {
    // 64 MB, like the other languages' main thread: several hundred thousand frames of a
    // simple recursive method. Runaway recursion in JIT-compiled code peaks at about seven
    // times the stack size in memory while HotSpot unwinds it, so bigger is not free.
    private static final long WORKER_STACK_BYTES = 64L << 20;
    private static final int MAX_NODES = 1_000_000;
    // Quad trees and nested integers nest in JSON, which the app reads at most 512 levels deep.
    private static final int MAX_DEPTH = 500;

    private static final Set<String> KINDS = new HashSet<>(Arrays.asList("graph", "narytree", "randomlist", "nexttree",
        "multilevel", "dlist", "treelist", "quadtree", "nested", "employee", "mountain", "master", "formula", "iterator", "badversion",
        "guessgame", "rand7", "matrix", "pages", "reader", "sea", "gridmaster", "robot", "read4", "readbuf"));
    /** Types whose missing value is written [] (an empty list or tree), not null. */
    private static final Set<String> NODES = new HashSet<>(Arrays.asList("ListNode", "TreeNode"));
    /** The types a test value can point into with "name[i]". */
    private static final Set<String> REFERABLE = new HashSet<>(Arrays.asList("ListNode", "TreeNode", "graph", "narytree",
        "randomlist", "nexttree", "multilevel", "dlist", "treelist"));
    private static final Pattern REFERENCE = Pattern.compile("([A-Za-z_][A-Za-z0-9_]*)\\[(\\d{1,9})\\]");
    private static final String[] QUADRANTS = {"topLeft", "topRight", "bottomLeft", "bottomRight"};

    private OpenGrindHarness() {}

    public static void main(String[] argv) throws Exception {
        Map<String, Object> spec = asObject(Json.parse(new String(Files.readAllBytes(Paths.get(argv[0])), StandardCharsets.UTF_8)));
        Emitter emitter = new Emitter(new FileOutputStream(argv[1], true));
        int start = Integer.parseInt(argv[2]);
        Object limit = spec.get("outputLimit");
        Capture capture = new Capture(limit == null ? 8192 : ((Number) limit).intValue());
        PrintStream captured = new PrintStream(capture, true, "UTF-8");
        System.setOut(captured);
        System.setErr(captured);

        // A Codebase phase may ask for a smaller stack, so recursion fails in Java where it fails in Python.
        Object stackMb = spec.get("stackMb");
        Throwable[] crash = new Throwable[1];
        Thread worker = new Thread(null, () -> {
            try {
                run(spec, emitter, capture, start);
            } catch (Throwable t) {
                crash[0] = t;
            }
        }, "opengrind-tests", stackMb == null ? WORKER_STACK_BYTES : ((Number) stackMb).longValue() << 20);
        worker.start();
        worker.join();
        if (crash[0] != null) emitter.emit(fatal("internal", stackTrace(crash[0])));
        // Threads the candidate started must not keep the run alive.
        Runtime.getRuntime().halt(0);
    }

    // ------------------------------------------------------------------ running

    private static void run(Map<String, Object> spec, Emitter emitter, Capture capture, int start) throws IOException {
        String entry = (String) spec.get("entry");
        String sourceFile = (String) spec.get("sourceFile");
        if (spec.get("files") != null) {
            for (Object file : asArray(spec.get("files"))) PROJECT_FILES.add((String) file);
        }
        Map<String, Object> methodNames = asObject(spec.get("methodNames"));
        Map<String, Object> signature = asObject(spec.get("signature"));
        boolean isFunction = "function".equals(signature.get("kind"));
        Map<String, Object> details = asObject(signature.get(isFunction ? "function" : "design"));
        List<Object> tests = asArray(spec.get("tests"));

        Class<?> cls;
        String className = isFunction ? "Solution" : entry;
        try {
            cls = Class.forName(className);
        } catch (ClassNotFoundException e) {
            emitter.emit(fatal("compile", "No class named " + className + " is defined."));
            return;
        } catch (ExceptionInInitializerError e) {
            emitter.emit(fatal("load", describe(e.getCause() == null ? e : e.getCause(), sourceFile)));
            return;
        }

        Method function = null;
        Constructor<?> constructor = null;
        Map<String, Method> methods = new LinkedHashMap<>();
        if (isFunction) {
            int arity = passedCount(asArray(details.get("params")));
            function = findMethod(cls, entry, arity);
            if (function == null) {
                emitter.emit(fatal("compile", "Class Solution has no method named " + entry + " taking " + arity + " argument" + (arity == 1 ? "" : "s") + "."));
                return;
            }
            if (!Modifier.isStatic(function.getModifiers())) {
                constructor = findConstructor(cls, 0);
                if (constructor == null) {
                    emitter.emit(fatal("compile", "Class Solution needs a constructor without arguments."));
                    return;
                }
            }
        } else {
            int arity = passedCount(asArray(details.get("constructor")));
            constructor = findConstructor(cls, arity);
            if (constructor == null) {
                emitter.emit(fatal("compile", "Class " + className + " has no constructor taking " + arity + " argument" + (arity == 1 ? "" : "s") + "."));
                return;
            }
            List<String> missing = new ArrayList<>();
            for (Object methodObject : asArray(details.get("methods"))) {
                Map<String, Object> method = asObject(methodObject);
                String op = (String) method.get("name");
                String javaName = (String) methodNames.get(op);
                Method found = findMethod(cls, javaName, passedCount(asArray(method.get("params"))));
                if (found == null) missing.add(javaName);
                else methods.put(op, found);
            }
            if (!missing.isEmpty()) {
                emitter.emit(fatal("compile", "Class " + className + " has no method named " + String.join(", ", missing) + " with the expected number of arguments."));
                return;
            }
        }

        String loadOutput = start == 0 ? capture.text() : "";
        for (int index = start; index < tests.size(); index++) {
            Map<String, Object> started = new LinkedHashMap<>();
            started.put("event", "start");
            started.put("index", (long) index);
            emitter.emit(started);
            capture.reset();
            if (!loadOutput.isEmpty()) {
                byte[] bytes = loadOutput.getBytes(StandardCharsets.UTF_8);
                capture.write(bytes, 0, bytes.length);
                loadOutput = "";
            }
            Map<String, Object> record = new LinkedHashMap<>();
            record.put("event", "case");
            record.put("index", (long) index);
            List<Object> rawArgs = asArray(tests.get(index));
            try {
                Object[] outcome = isFunction
                    ? callFunction(function, constructor, details, rawArgs, sourceFile)
                    : callDesign(constructor, methods, details, rawArgs, sourceFile);
                record.put("ok", true);
                record.put("actual", outcome[0]);
                record.put("ms", outcome[1]);
            } catch (CaseFailure failure) {
                record.put("ok", false);
                record.put("error", failure.text);
                record.put("kind", failure.kind);
                if (failure.partial != null) record.put("actual", failure.partial);
            }
            System.out.flush();
            record.put("stdout", capture.text());
            record.put("truncated", capture.truncated());
            emitter.emit(record);
        }
        Map<String, Object> done = new LinkedHashMap<>();
        done.put("event", "done");
        emitter.emit(done);
    }

    private static Object[] callFunction(Method method, Constructor<?> constructor, Map<String, Object> details,
                                         List<Object> rawArgs, String sourceFile) throws CaseFailure {
        List<Object> params = asArray(details.get("params"));
        Values values = new Values();
        Object[] all = values.build(params, rawArgs, method.getGenericParameterTypes());
        Object[] args = passedOnly(params, all);
        Object instance = null;
        long elapsed = 0;
        Object result;
        try {
            if (constructor != null) instance = constructor.newInstance();
            long started = System.nanoTime();
            result = method.invoke(instance, args);
            elapsed = System.nanoTime() - started;
        } catch (InvocationTargetException e) {
            throw failure(values.overrunOr(e.getCause()), sourceFile, null);
        } catch (ReflectiveOperationException e) {
            throw new CaseFailure("Couldn't call " + method.getName() + ": " + e, "internal", null);
        }
        Throwable overrun = values.overrunOr(null);
        if (overrun != null) throw failure(overrun, sourceFile, null);
        Object inPlace = details.get("inPlaceArgument");
        try {
            if (inPlace != null) {
                // An index over all parameters: the mutated one may not be passed (the list a given node is in).
                int index = ((Number) inPlace).intValue();
                int slot = slot(params, index);
                Class<?> declared = slot < 0 ? null : method.getParameterTypes()[slot];
                return new Object[] {encode(all[index], typeOf(params.get(index)), declared), elapsed / 1e6};
            }
            if (Boolean.TRUE.equals(details.get("returnsNode"))) {
                return new Object[] {values.locate(params, result), elapsed / 1e6};
            }
            Object value = method.getReturnType() == void.class ? null : result;
            if (Boolean.TRUE.equals(details.get("returnsCopy"))) values.checkNew(value);
            return new Object[] {encode(value, (String) details.get("returns"), method.getReturnType()), elapsed / 1e6};
        } catch (RuntimeException e) {
            throw new CaseFailure(describe(e, sourceFile), "exception", null);
        }
    }

    private static Object[] callDesign(Constructor<?> constructor, Map<String, Method> methods, Map<String, Object> details,
                                       List<Object> rawArgs, String sourceFile) throws CaseFailure {
        String className = (String) details.get("className");
        List<Object> constructorParams = asArray(details.get("constructor"));
        Map<String, Map<String, Object>> specs = new HashMap<>();
        for (Object m : asArray(details.get("methods"))) specs.put((String) asObject(m).get("name"), asObject(m));
        List<Object> ops = asArray(rawArgs.get(0));
        List<Object> opArgs = asArray(rawArgs.get(1));
        List<Object> outputs = new ArrayList<>();
        Set<Integer> piped = new TreeSet<>();
        Values built = new Values();
        long elapsed = 0;
        Object instance = null;
        try {
            for (int step = 0; step < ops.size(); step++) {
                String op = (String) ops.get(step);
                List<Object> values = pipe(step < opArgs.size() ? asArray(opArgs.get(step)) : new ArrayList<>(), outputs, piped, step);
                try {
                    // A later call named after the class makes a new instance (a codec's second end).
                    if (step == 0 || op.equals(className)) {
                        Object[] args = passedOnly(constructorParams, built.build(constructorParams, values, constructor.getGenericParameterTypes()));
                        long started = System.nanoTime();
                        instance = constructor.newInstance(args);
                        elapsed += System.nanoTime() - started;
                        if (built.overrunOr(null) != null) throw new InvocationTargetException(null);
                        outputs.add(null);
                        continue;
                    }
                    Method method = methods.get(op);
                    if (method == null) throw new CaseFailure("unknown operation '" + op + "' in the test", "internal", outputs);
                    Map<String, Object> spec = specs.get(op);
                    List<Object> params = asArray(spec.get("params"));
                    Object[] all = built.build(params, values, method.getGenericParameterTypes());
                    Object[] args = passedOnly(params, all);
                    char[] buffer = null;
                    for (int i = 0; i < params.size(); i++) if ("readbuf".equals(typeOf(params.get(i)))) buffer = (char[]) all[i];
                    long started = System.nanoTime();
                    Object result = method.invoke(Modifier.isStatic(method.getModifiers()) ? null : instance, args);
                    elapsed += System.nanoTime() - started;
                    // A call past a limit fails the test even if the code caught it (reported just below).
                    if (built.overrunOr(null) != null) throw new InvocationTargetException(null);
                    if (buffer != null) outputs.add(readText(buffer, result));
                    else outputs.add(method.getReturnType() == void.class ? null : encode(result, (String) spec.get("returns"), method.getReturnType()));
                } catch (InvocationTargetException e) {
                    CaseFailure failure = failure(built.overrunOr(e.getCause()), sourceFile, outputs);
                    failure.text += " [operation " + step + ": " + op + "]";
                    throw failure;
                } catch (ReflectiveOperationException e) {
                    throw new CaseFailure("Couldn't call " + op + ": " + e, "internal", outputs);
                } catch (RuntimeException e) {
                    throw new CaseFailure(describe(e, sourceFile) + " [operation " + step + ": " + op + "]", "exception", outputs);
                }
            }
        } catch (CaseFailure failure) {
            hide(failure.partial, piped);
            throw failure;
        }
        hide(outputs, piped);
        return new Object[] {outputs, elapsed / 1e6};
    }

    /** What a method that fills a readbuf answers: the text in the first `count` places. */
    private static String readText(char[] buffer, Object count) {
        if (!(count instanceof Number) || ((Number) count).longValue() < 0 || ((Number) count).longValue() > buffer.length) {
            throw new IllegalArgumentException("returned " + count + ", but the buffer holds " + buffer.length + " characters");
        }
        int n = ((Number) count).intValue();
        for (int i = 0; i < n; i++) {
            if (buffer[i] == 0) throw new IllegalArgumentException("returned " + n + ", but the first " + n + " places of the buffer were not all written");
        }
        return new String(buffer, 0, n);
    }

    /** {"from": k} in a call's inputs stands for call k's output, as this harness encoded it. */
    private static List<Object> pipe(List<Object> values, List<Object> outputs, Set<Integer> piped, int step) throws CaseFailure {
        List<Object> out = new ArrayList<>(values.size());
        for (Object v : values) {
            if (v instanceof Map && ((Map<?, ?>) v).size() == 1 && ((Map<?, ?>) v).containsKey("from")) {
                Object from = ((Map<?, ?>) v).get("from");
                if (!(from instanceof Long) || (Long) from < 0 || (Long) from >= step) {
                    throw new CaseFailure("test data: call " + step + " takes the output of " + Json.write(from) + ", which isn't an earlier call", "internal", null);
                }
                int k = (int) (long) (Long) from;
                piped.add(k);
                v = outputs.get(k);
            }
            out.add(v);
        }
        return out;
    }

    /** Outputs passed on to a later call are reported as null: they differ between correct solutions. */
    private static void hide(List<Object> outputs, Set<Integer> piped) {
        if (outputs == null) return;
        for (int k : piped) if (k < outputs.size()) outputs.set(k, null);
    }

    private static boolean isPassed(Object param) {
        Map<String, Object> p = asObject(param);
        return !Boolean.FALSE.equals(p.get("passed")) && globalClass(typeOf(p)) == null;
    }

    private static int passedCount(List<Object> params) {
        int n = 0;
        for (Object p : params) if (isPassed(p)) n++;
        return n;
    }

    /** The argument position of parameter {@code index}, or -1 if it isn't passed. */
    private static int slot(List<Object> params, int index) {
        if (!isPassed(params.get(index))) return -1;
        int slot = 0;
        for (int i = 0; i < index; i++) if (isPassed(params.get(i))) slot++;
        return slot;
    }

    private static Object[] passedOnly(List<Object> params, Object[] all) {
        Object[] args = new Object[passedCount(params)];
        for (int i = 0, slot = 0; i < params.size(); i++) if (isPassed(params.get(i))) args[slot++] = all[i];
        return args;
    }

    private static String typeOf(Object param) {
        return (String) asObject(param).get("type");
    }

    private static Method findMethod(Class<?> cls, String name, int arity) {
        for (Class<?> c = cls; c != null && c != Object.class; c = c.getSuperclass()) {
            for (Method m : c.getDeclaredMethods()) {
                if (m.getName().equals(name) && m.getParameterCount() == arity && !m.isBridge() && !m.isSynthetic()) {
                    m.setAccessible(true);
                    return m;
                }
            }
        }
        return null;
    }

    private static Constructor<?> findConstructor(Class<?> cls, int arity) {
        for (Constructor<?> c : cls.getDeclaredConstructors()) {
            if (c.getParameterCount() == arity) {
                c.setAccessible(true);
                return c;
            }
        }
        return null;
    }

    // ------------------------------------------------------------------ JSON -> Java

    private static Object fromJson(Object v, Type type) {
        if (type instanceof WildcardType) return fromJson(v, ((WildcardType) type).getUpperBounds()[0]);
        if (type instanceof ParameterizedType) {
            ParameterizedType p = (ParameterizedType) type;
            Class<?> raw = (Class<?>) p.getRawType();
            Type element = p.getActualTypeArguments()[0];
            if (v == null) return null;
            Collection<Object> out = newCollection(raw, type);
            for (Object item : asArray(v)) out.add(fromJson(item, element));
            return out;
        }
        if (!(type instanceof Class)) throw new IllegalArgumentException("unsupported parameter type " + type.getTypeName());
        Class<?> c = (Class<?>) type;
        if (v == null && !c.isPrimitive()) return null;
        if (c == int.class || c == Integer.class) return toInt(v);
        if (c == long.class || c == Long.class) return toLong(v);
        if (c == double.class || c == Double.class) return toDouble(v);
        if (c == float.class || c == Float.class) return (float) toDouble(v);
        if (c == boolean.class || c == Boolean.class) {
            if (v instanceof Boolean) return v;
            throw new IllegalArgumentException("expected true or false, got " + Json.write(v));
        }
        if (c == char.class || c == Character.class) {
            if (v instanceof String && ((String) v).length() == 1) return ((String) v).charAt(0);
            throw new IllegalArgumentException("expected a one-character string, got " + Json.write(v));
        }
        if (c == String.class) {
            if (v instanceof String) return v;
            throw new IllegalArgumentException("expected a string, got " + Json.write(v));
        }
        if (c == ListNode.class) return buildList(asArray(v));
        if (c == TreeNode.class) return buildTree(asArray(v), null);
        if (c.isArray()) {
            List<Object> items = asArray(v);
            Object array = Array.newInstance(c.getComponentType(), items.size());
            for (int i = 0; i < items.size(); i++) Array.set(array, i, fromJson(items.get(i), c.getComponentType()));
            return array;
        }
        if (c == Object.class) return v;
        throw new IllegalArgumentException("unsupported parameter type " + c.getTypeName());
    }

    private static Collection<Object> newCollection(Class<?> raw, Type type) {
        if (raw == List.class || raw == ArrayList.class || raw == Collection.class || raw == Iterable.class) return new ArrayList<>();
        if (raw == LinkedList.class || raw == Deque.class || raw == Queue.class) return new LinkedList<>();
        if (raw == ArrayDeque.class) return new ArrayDeque<>();
        throw new IllegalArgumentException("unsupported parameter type " + type.getTypeName());
    }

    /** Built items in the container type the candidate declared (null: a list). */
    private static Object container(Type declared, List<Object> items) {
        Class<?> raw = rawClass(declared);
        if (raw == null) return items;
        if (raw.isArray()) {
            Object array = Array.newInstance(raw.getComponentType(), items.size());
            for (int i = 0; i < items.size(); i++) Array.set(array, i, items.get(i));
            return array;
        }
        Collection<Object> out = newCollection(raw, declared);
        out.addAll(items);
        return out;
    }

    private static Class<?> rawClass(Type t) {
        if (t instanceof Class) return (Class<?>) t;
        if (t instanceof ParameterizedType) return (Class<?>) ((ParameterizedType) t).getRawType();
        if (t instanceof WildcardType) return rawClass(((WildcardType) t).getUpperBounds()[0]);
        return null;
    }

    private static Type elementType(Type t) {
        if (t instanceof ParameterizedType) return ((ParameterizedType) t).getActualTypeArguments()[0];
        if (t instanceof Class && ((Class<?>) t).isArray()) return ((Class<?>) t).getComponentType();
        if (t instanceof GenericArrayType) return ((GenericArrayType) t).getGenericComponentType();
        if (t instanceof WildcardType) return elementType(((WildcardType) t).getUpperBounds()[0]);
        return null;
    }

    private static int toInt(Object v) {
        long x = toLong(v);
        if (x < Integer.MIN_VALUE || x > Integer.MAX_VALUE) throw new IllegalArgumentException(x + " does not fit in an int");
        return (int) x;
    }

    private static long toLong(Object v) {
        if (v instanceof Long) return (Long) v;
        if (v instanceof Double && (Double) v == Math.rint((Double) v)) return (long) (double) (Double) v;
        throw new IllegalArgumentException("expected an integer, got " + Json.write(v));
    }

    private static double toDouble(Object v) {
        if (v instanceof Number) return ((Number) v).doubleValue();
        throw new IllegalArgumentException("expected a number, got " + Json.write(v));
    }

    // Built back to front with only ListNode(int): a candidate's own ListNode may have no
    // other constructor.
    private static ListNode buildList(List<Object> values) {
        ListNode head = null;
        for (int i = values.size() - 1; i >= 0; i--) {
            ListNode node = new ListNode(toInt(values.get(i)));
            node.next = head;
            head = node;
        }
        return head;
    }

    private static TreeNode buildTree(List<Object> values, List<Object> positions) {
        return levelOrder(values, positions, v -> new TreeNode(toInt(v)), (n, c) -> n.left = c, (n, c) -> n.right = c);
    }

    /** Level order with nulls. positions, if given, gets the node made from each value at its index. */
    private static <N> N levelOrder(List<Object> values, List<Object> positions, Function<Object, N> make,
                                    BiConsumer<N, N> setLeft, BiConsumer<N, N> setRight) {
        if (values.isEmpty() || values.get(0) == null) return null;
        N root = make.apply(values.get(0));
        if (positions != null) positions.set(0, root);
        List<N> queue = new ArrayList<>();
        queue.add(root);
        int front = 0;
        int i = 1;
        while (front < queue.size() && i < values.size()) {
            N node = queue.get(front++);
            for (int side = 0; side < 2; side++, i++) {
                if (i >= values.size() || values.get(i) == null) continue;
                N child = make.apply(values.get(i));
                if (side == 0) setLeft.accept(node, child);
                else setRight.accept(node, child);
                if (positions != null) positions.set(i, child);
                queue.add(child);
            }
        }
        return root;
    }

    // ------------------------------------------------------------------ test values with kinds

    /** The class the candidate's class extends for a provided global, or null. */
    private static String globalClass(String type) {
        if ("badversion".equals(type)) return "VersionControl";
        if ("guessgame".equals(type)) return "GuessGame";
        if ("rand7".equals(type)) return "Rand7";
        if ("read4".equals(type)) return "Reader4";
        return null;
    }

    /** The type inside any list<...>. */
    private static String base(String type) {
        if (type == null) return "";
        while (type.startsWith("list<") && type.endsWith(">")) type = type.substring(5, type.length() - 1);
        return type;
    }

    /**
     * One test's values as they are built, so that later values can name their nodes ("root[3]"),
     * and the answer can be found among them (returnsNode) or checked against them (returnsCopy).
     */
    private static final class Values {
        /** Each argument's nodes by position (null for an empty slot), by parameter name. */
        private final Map<String, List<Object>> positions = new HashMap<>();
        private final Set<Object> nodes = Collections.newSetFromMap(new IdentityHashMap<>());
        /** The objects (null: a global's class) whose calls are counted, with their classes. */
        private final List<Object[]> limited = new ArrayList<>();

        /**
         * Every parameter's value, in parameter order. Those that aren't passed are built first (they
         * install a global, or hold the nodes the others name), then the passed ones, each in order.
         */
        Object[] build(List<Object> params, List<Object> raw, Type[] types) throws CaseFailure {
            if (raw.size() != params.size()) {
                throw new CaseFailure("the test passes " + raw.size() + " arguments but the method takes " + params.size(), "internal", null);
            }
            Object[] all = new Object[params.size()];
            for (int round = 0; round < 2; round++) {
                int slot = 0;
                for (int i = 0; i < params.size(); i++) {
                    Map<String, Object> p = asObject(params.get(i));
                    boolean passed = isPassed(p);
                    Type declared = passed ? types[slot++] : null;
                    if (passed != (round == 1)) continue;
                    String name = (String) p.get("name");
                    try {
                        all[i] = value(raw.get(i), typeOf(p), declared, name, p.get("maxCalls"));
                    } catch (TestDataError e) {
                        throw new CaseFailure(e.getMessage(), "internal", null);
                    } catch (RuntimeException e) {
                        if (!passed) throw new CaseFailure("test data: couldn't build " + name + ": " + e.getMessage(), "internal", null);
                        // The declared parameter type can't hold the test's value: the candidate's choice.
                        throw new CaseFailure("Couldn't pass argument " + slot + " as " + declared.getTypeName() + ": " + e.getMessage(), "exception", null);
                    }
                }
            }
            return all;
        }

        /** One value as the type the candidate declared (null: not passed, so its natural type). */
        private Object value(Object v, String type, Type declared, String name, Object maxCalls) {
            boolean structure = "ListNode".equals(type) || "TreeNode".equals(type);
            if (!structure && !KINDS.contains(base(type))) return declared == null ? v : fromJson(v, declared);
            if (type.startsWith("list<")) {
                if (v == null) return null;
                String element = type.substring(5, type.length() - 1);
                List<Object> items = new ArrayList<>();
                for (Object item : asArray(v)) items.add(value(item, element, elementType(declared), null, maxCalls));
                return container(declared, items);
            }
            Class<?> raw = rawClass(declared);
            // A list or tree parameter declared as something else is converted as it always was.
            if (structure && raw != null && raw != ("ListNode".equals(type) ? ListNode.class : TreeNode.class)) return fromJson(v, declared);
            if (v == null && globalClass(type) == null) return null;
            Object built = v instanceof String && REFERABLE.contains(type) ? node((String) v) : make(v, type, name, maxCalls);
            if (built != null && raw != null && !raw.isInstance(built)) {
                throw new IllegalArgumentException("the test's value is a " + built.getClass().getName());
            }
            return built;
        }

        private Object make(Object v, String type, String name, Object maxCalls) {
            long limit = maxCalls == null ? -1 : toLong(maxCalls);
            switch (type) {
                case "ListNode": return linked(v, name);
                case "TreeNode": {
                    List<Object> values = asArray(v);
                    List<Object> at = new ArrayList<>(Collections.nCopies(values.size(), null));
                    TreeNode root = buildTree(values, at);
                    register(name, at);
                    return root;
                }
                case "graph": return records(asArray(v), "neighbors", name);
                case "narytree": return records(asArray(v), "children", name);
                case "randomlist": return randomList(asArray(v), name);
                case "multilevel": return multilevel(asArray(v), name);
                case "nexttree": {
                    Shape shape = Shape.of("Node");
                    List<Object> values = asArray(v);
                    List<Object> at = new ArrayList<>(Collections.nCopies(values.size(), null));
                    Object root = levelOrder(values, at, shape::make, (n, c) -> shape.set(n, "left", c), (n, c) -> shape.set(n, "right", c));
                    register(name, at);
                    return root;
                }
                case "dlist": return dlist(asArray(v), name);
                case "treelist": {
                    Shape shape = Shape.of("Node");
                    List<Object> values = asArray(v);
                    List<Object> at = new ArrayList<>(Collections.nCopies(values.size(), null));
                    Object root = levelOrder(values, at, shape::make, (n, c) -> shape.set(n, "left", c), (n, c) -> shape.set(n, "right", c));
                    register(name, at);
                    return root;
                }
                case "quadtree": return quad(v, Shape.of("Node"));
                case "nested": return nested(v, Shape.of("NestedInteger"));
                case "employee": {
                    Shape shape = Shape.of("Employee");
                    List<Object> record = asArray(v);
                    Object employee = shape.make();
                    shape.setJson(employee, "id", record.get(0));
                    shape.setJson(employee, "importance", record.get(1));
                    shape.setJson(employee, "subordinates", record.get(2));
                    return employee;
                }
                case "mountain": {
                    Shape shape = Shape.of("MountainArray");
                    Object mountain = shape.construct(new Class<?>[] {int[].class, long.class}, fromJson(v, int[].class), limit);
                    limited.add(new Object[] {shape, mountain});
                    return mountain;
                }
                case "master": {
                    Map<String, Object> game = asObject(v);
                    return Shape.of("Master").construct(new Class<?>[] {String.class, int.class},
                        fromJson(game.get("secret"), String.class), toInt(game.get("guesses")));
                }
                case "matrix": return limited(Shape.of("BinaryMatrix"), new Class<?>[] {int[][].class, long.class}, fromJson(v, int[][].class), limit);
                case "pages": {
                    Map<String, String[]> links = new HashMap<>();
                    for (Map.Entry<String, Object> page : asObject(v).entrySet()) links.put(page.getKey(), (String[]) fromJson(page.getValue(), (Type) String[].class));
                    return limited(Shape.of("HtmlParser"), new Class<?>[] {Map.class, long.class}, links, limit);
                }
                case "reader": return limited(Shape.of("ArrayReader"), new Class<?>[] {int[].class, long.class}, fromJson(v, int[].class), limit);
                case "sea": return limited(Shape.of("Sea"), new Class<?>[] {int[][].class, long.class}, fromJson(v, int[][].class), limit);
                case "gridmaster": {
                    Map<String, Object> game = asObject(v);
                    return limited(Shape.of("GridMaster"), new Class<?>[] {int[][].class, int[].class, int[].class, long.class},
                        fromJson(game.get("grid"), int[][].class), fromJson(game.get("start"), int[].class), fromJson(game.get("target"), int[].class), limit);
                }
                case "robot": {
                    Map<String, Object> room = asObject(v);
                    return limited(Shape.of("Robot"), new Class<?>[] {int[][].class, int.class, int.class, long.class},
                        fromJson(room.get("grid"), int[][].class), toInt(room.get("row")), toInt(room.get("col")), limit);
                }
                case "readbuf": {
                    char[] buffer = new char[toInt(v)];
                    return buffer;
                }
                case "formula": return Shape.of("CustomFunction").construct(new Class<?>[] {int.class}, toInt(v));
                case "iterator": {
                    List<Integer> values = new ArrayList<>();
                    for (Object x : asArray(v)) values.add(toInt(x));
                    return new ValuesIterator(values);
                }
                default: {
                    // A provided global: the class the candidate's class extends holds it, reset for this test.
                    Shape shape = Shape.of(globalClass(type));
                    if ("read4".equals(type)) {
                        shape.set(null, "file", fromJson(v, String.class));
                        shape.set(null, "at", 0);
                    } else if ("badversion".equals(type)) shape.set(null, "bad", toInt(v));
                    else if ("guessgame".equals(type)) shape.set(null, "pick", toInt(v));
                    else shape.set(null, "random", new Random(toLong(v)));
                    shape.set(null, "limit", limit);
                    shape.set(null, "calls", 0L);
                    shape.set(null, "overrun", null);
                    limited.add(new Object[] {shape, null});
                    return null;
                }
            }
        }

        /** Builds a provided object whose calls are counted against its limit. */
        private Object limited(Shape shape, Class<?>[] types, Object... args) {
            Object made = shape.construct(types, args);
            limited.add(new Object[] {shape, made});
            return made;
        }

        /** A linked list, or {"values": [...], "tailTo": "name[i]"}: one whose last node links into a list. */
        private ListNode linked(Object v, String name) {
            Object tail = null;
            List<Object> values;
            if (v instanceof Map) {
                Map<String, Object> shared = asObject(v);
                values = asArray(shared.get("values"));
                tail = shared.get("tailTo");
                if (values.isEmpty() || !(tail instanceof String)) throw new TestDataError("test data: a list with tailTo needs values and a node to link to");
            } else {
                values = asArray(v);
            }
            ListNode head = buildList(values);
            List<Object> at = new ArrayList<>();
            ListNode last = null;
            for (ListNode node = head; node != null; node = node.next) {
                at.add(node);
                last = node;
            }
            // First, so that a list can link into itself (a cycle).
            register(name, at);
            if (tail != null) {
                Object target = node((String) tail);
                if (!(target instanceof ListNode)) throw new TestDataError("test data: " + tail + " is not a node");
                last.next = (ListNode) target;
            }
            return head;
        }

        /** graph, narytree: [[val, [positions in the list field]], ...]; position 0 is the one passed. */
        private Object records(List<Object> records, String listField, String name) {
            Shape shape = Shape.of("Node");
            List<Object> at = new ArrayList<>();
            for (Object record : records) at.add(shape.make(asArray(record).get(0)));
            for (int i = 0; i < records.size(); i++) {
                List<Object> links = new ArrayList<>();
                for (Object position : asArray(asArray(records.get(i)).get(1))) links.add(at(at, position));
                shape.setList(at.get(i), listField, links);
            }
            register(name, at);
            return at.isEmpty() ? null : at.get(0);
        }

        /** [[val, position of random or null], ...] in list order. */
        private Object randomList(List<Object> records, String name) {
            Shape shape = Shape.of("Node");
            List<Object> at = new ArrayList<>();
            for (Object record : records) at.add(shape.make(asArray(record).get(0)));
            for (int i = 0; i < records.size(); i++) {
                shape.set(at.get(i), "next", i + 1 < at.size() ? at.get(i + 1) : null);
                shape.set(at.get(i), "random", at(at, asArray(records.get(i)).get(1)));
            }
            register(name, at);
            return at.isEmpty() ? null : at.get(0);
        }

        /** [[val, position of next or null, position of child or null], ...]; prev is set from next. */
        private Object multilevel(List<Object> records, String name) {
            Shape shape = Shape.of("Node");
            List<Object> at = new ArrayList<>();
            for (Object record : records) at.add(shape.make(asArray(record).get(0)));
            for (int i = 0; i < records.size(); i++) {
                List<Object> record = asArray(records.get(i));
                Object next = at(at, record.get(1));
                shape.set(at.get(i), "next", next);
                shape.set(at.get(i), "child", at(at, record.get(2)));
                if (next != null) shape.set(next, "prev", at.get(i));
            }
            register(name, at);
            return at.isEmpty() ? null : at.get(0);
        }

        /** The values in order; prev and next are set from them. */
        private Object dlist(List<Object> values, String name) {
            Shape shape = Shape.of("Node");
            List<Object> at = new ArrayList<>();
            for (Object value : values) at.add(shape.make(value));
            for (int i = 0; i + 1 < at.size(); i++) {
                shape.set(at.get(i), "next", at.get(i + 1));
                shape.set(at.get(i + 1), "prev", at.get(i));
            }
            register(name, at);
            return at.isEmpty() ? null : at.get(0);
        }

        /** A leaf is 0 or 1; an inner node [topLeft, topRight, bottomLeft, bottomRight]. */
        private Object quad(Object v, Shape shape) {
            if (v == null) return null;
            Object node = shape.make();
            if (v instanceof List) {
                List<Object> parts = asArray(v);
                if (parts.size() != 4) throw new TestDataError("test data: an inner quad tree node needs four children");
                shape.set(node, "isLeaf", false);
                for (int i = 0; i < 4; i++) shape.set(node, QUADRANTS[i], quad(parts.get(i), shape));
            } else {
                shape.set(node, "val", toLong(v) != 0);
                shape.set(node, "isLeaf", true);
            }
            nodes.add(node);
            return node;
        }

        private Object nested(Object v, Shape shape) {
            if (!(v instanceof List)) return shape.construct(new Class<?>[] {int.class}, toInt(v));
            Object list = shape.construct(new Class<?>[0]);
            for (Object item : (List<?>) v) shape.call(list, "add", nested(item, shape));
            return list;
        }

        private static Object at(List<Object> nodes, Object position) {
            if (position == null) return null;
            long i = toLong(position);
            if (i < 0 || i >= nodes.size()) throw new TestDataError("test data: there is no node at position " + i);
            return nodes.get((int) i);
        }

        private void register(String name, List<Object> at) {
            if (name != null) positions.put(name, at);
            for (Object node : at) if (node != null) nodes.add(node);
        }

        /** "name[i]": the node at position i of the earlier argument name. */
        private Object node(String reference) {
            Matcher m = REFERENCE.matcher(reference);
            List<Object> at = m.matches() ? positions.get(m.group(1)) : null;
            int i = at == null ? -1 : Integer.parseInt(m.group(2));
            if (at == null || i >= at.size() || at.get(i) == null) throw new TestDataError("test data: " + reference + " is not a node");
            return at.get(i);
        }

        /** returnsNode: where the returned node is, in the first argument (in parameter order) that has it. */
        Object locate(List<Object> params, Object node) {
            if (node == null) return null;
            for (Object param : params) {
                String name = (String) asObject(param).get("name");
                List<Object> at = positions.get(name);
                if (at == null) continue;
                for (int i = 0; i < at.size(); i++) if (at.get(i) == node) return name + "[" + i + "]";
            }
            return "a node that isn't in the input";
        }

        /** returnsCopy: no node reachable from the answer may be one built for the arguments. */
        void checkNew(Object answer) {
            Deque<Object> stack = new ArrayDeque<>();
            Set<Object> seen = Collections.newSetFromMap(new IdentityHashMap<>());
            for (Object root : answer instanceof Iterable || (answer != null && answer.getClass().isArray()) ? items(answer) : Collections.singletonList(answer)) {
                if (root != null) stack.push(root);
            }
            ClassLoader ours = OpenGrindHarness.class.getClassLoader();
            while (!stack.isEmpty() && seen.size() <= MAX_NODES) {
                Object node = stack.pop();
                if (!seen.add(node)) continue;
                if (nodes.contains(node)) throw new IllegalStateException("returned a node of the input; the answer must be new nodes");
                if (node.getClass().getClassLoader() != ours) continue;
                for (Field f : links(node.getClass())) {
                    Object link = Shape.read(f, node);
                    if (link == null) continue;
                    if (link.getClass() == node.getClass()) stack.push(link);
                    else if (link instanceof Iterable || link.getClass().isArray()) {
                        for (Object item : items(link)) if (item != null && item.getClass() == node.getClass()) stack.push(item);
                    }
                }
            }
        }

        /** The first call past a limit in this test, which fails it even if the code caught it; else {@code otherwise}. */
        Throwable overrunOr(Throwable otherwise) {
            for (Object[] entry : limited) {
                Object overrun = ((Shape) entry[0]).get(entry[1], "overrun");
                if (overrun != null) return (Throwable) overrun;
            }
            return otherwise;
        }
    }

    private static final Map<Class<?>, List<Field>> LINKS = new HashMap<>();

    /** A node class's fields that can hold other nodes. */
    private static List<Field> links(Class<?> cls) {
        List<Field> found = LINKS.get(cls);
        if (found == null) {
            found = new ArrayList<>();
            for (Class<?> c = cls; c != null && c != Object.class; c = c.getSuperclass()) {
                for (Field f : c.getDeclaredFields()) {
                    if (Modifier.isStatic(f.getModifiers()) || f.getType().isPrimitive()) continue;
                    f.setAccessible(true);
                    found.add(f);
                }
            }
            LINKS.put(cls, found);
        }
        return found;
    }

    private static List<Object> items(Object x) {
        List<Object> out = new ArrayList<>();
        if (x == null) return out;
        if (x instanceof Iterable) {
            for (Object item : (Iterable<?>) x) out.add(item);
        } else if (x.getClass().isArray()) {
            for (int i = 0; i < Array.getLength(x); i++) out.add(Array.get(x, i));
        } else {
            throw new IllegalArgumentException("expected a list, got a " + x.getClass().getName());
        }
        return out;
    }

    // ------------------------------------------------------------------ Java -> JSON

    /** An empty linked list or tree is {@code []} in JSON, not {@code null}. */
    private static Object toPlain(Object x, Class<?> declared) {
        if (x == null && (declared == ListNode.class || declared == TreeNode.class)) return new ArrayList<>();
        return toPlain(x);
    }

    private static Object toPlain(Object x) {
        if (x == null || x instanceof Boolean || x instanceof String) return x;
        if (x instanceof Character) return String.valueOf(x);
        if (x instanceof Integer || x instanceof Long || x instanceof Short || x instanceof Byte) return ((Number) x).longValue();
        if (x instanceof Double || x instanceof Float) {
            double d = ((Number) x).doubleValue();
            if (Double.isNaN(d)) return "NaN";
            if (Double.isInfinite(d)) return d > 0 ? "Infinity" : "-Infinity";
            return d;
        }
        if (x instanceof ListNode) {
            List<Object> out = new ArrayList<>();
            for (ListNode node = (ListNode) x; node != null; node = node.next) {
                if (out.size() >= MAX_NODES) throw new IllegalStateException("the returned linked list has more than 1,000,000 nodes (is there a cycle?)");
                out.add((long) node.val);
            }
            return out;
        }
        if (x instanceof TreeNode) {
            List<Object> out = new ArrayList<>();
            List<TreeNode> queue = new ArrayList<>();
            queue.add((TreeNode) x);
            for (int front = 0; front < queue.size(); front++) {
                TreeNode node = queue.get(front);
                if (node == null) {
                    out.add(null);
                    continue;
                }
                if (queue.size() > 2 * MAX_NODES) throw new IllegalStateException("the returned tree has more than 1,000,000 nodes (is there a cycle?)");
                out.add((long) node.val);
                queue.add(node.left);
                queue.add(node.right);
            }
            while (!out.isEmpty() && out.get(out.size() - 1) == null) out.remove(out.size() - 1);
            return out;
        }
        if (x.getClass().isArray()) {
            int n = Array.getLength(x);
            List<Object> out = new ArrayList<>(n);
            for (int i = 0; i < n; i++) out.add(toPlain(Array.get(x, i)));
            return out;
        }
        if (x instanceof Iterable) {
            List<Object> out = new ArrayList<>();
            for (Object item : (Iterable<?>) x) out.add(toPlain(item));
            return out;
        }
        if (x instanceof Map) {
            Map<String, Object> out = new LinkedHashMap<>();
            for (Map.Entry<?, ?> e : ((Map<?, ?>) x).entrySet()) out.put(String.valueOf(e.getKey()), toPlain(e.getValue()));
            return out;
        }
        throw new IllegalArgumentException("returned a " + x.getClass().getName() + ", which can't be compared with the expected answer");
    }

    /** A returned value (or a mutated argument) as JSON, by its type in the signature. */
    private static Object encode(Object x, String type, Class<?> declared) {
        // A list of linked lists or trees goes item by item, so an empty one inside is [] as in the other languages.
        if (type.startsWith("list<") && NODES.contains(base(type)) && x != null) {
            List<Object> out = new ArrayList<>();
            for (Object item : items(x)) out.add(encode(item, type.substring(5, type.length() - 1), null));
            return out;
        }
        if (!KINDS.contains(base(type))) {
            if (declared == null) declared = "ListNode".equals(type) ? ListNode.class : "TreeNode".equals(type) ? TreeNode.class : Object.class;
            return toPlain(x, declared);
        }
        if (type.startsWith("list<")) {
            if (x == null) return null;
            List<Object> out = new ArrayList<>();
            for (Object item : items(x)) out.add(encode(item, type.substring(5, type.length() - 1), null));
            return out;
        }
        switch (type) {
            case "graph": return encodeRecords(x, "neighbors", "graph");
            case "narytree": return encodeRecords(x, "children", "tree");
            case "randomlist": return encodeRandomList(x);
            case "nexttree": return encodeLevels(x);
            case "multilevel": return encodeMultilevel(x);
            case "dlist": return encodeChain(x, "prev", "next");
            case "treelist": return encodeChain(x, "left", "right");
            case "quadtree": return encodeQuad(Shape.of("Node"), x, 0);
            case "nested": return encodeNested(Shape.of("NestedInteger"), x, 0);
            case "employee": {
                if (x == null) return null;
                Shape shape = Shape.of("Employee");
                return Arrays.asList(toPlain(shape.get(x, "id")), toPlain(shape.get(x, "importance")), toPlain(shape.get(x, "subordinates")));
            }
            case "master": return x == null ? null : Shape.of("Master").get(x, "found");
            case "robot": return x == null ? null : Shape.of("Robot").call(x, "done");
            default: return toPlain(x);
        }
    }

    /**
     * graph, narytree: numbered depth-first from the returned node, following the list in order (a node
     * met again keeps its first number); each record [val, [numbers of the list's nodes]].
     */
    private static Object encodeRecords(Object root, String listField, String noun) {
        List<Object> out = new ArrayList<>();
        if (root == null) return out;
        Shape shape = Shape.of("Node");
        Map<Object, Long> number = new IdentityHashMap<>();
        List<Object> order = new ArrayList<>();
        Deque<Object> stack = new ArrayDeque<>();
        stack.push(root);
        while (!stack.isEmpty()) {
            Object node = stack.pop();
            if (number.containsKey(node)) continue;
            if (order.size() >= MAX_NODES) throw new IllegalStateException("the returned " + noun + " has more than 1,000,000 nodes");
            number.put(node, (long) order.size());
            order.add(node);
            List<Object> links = items(shape.get(node, listField));
            for (int i = links.size() - 1; i >= 0; i--) if (links.get(i) != null) stack.push(links.get(i));
        }
        for (Object node : order) {
            List<Object> links = new ArrayList<>();
            for (Object link : items(shape.get(node, listField))) links.add(link == null ? null : number.get(link));
            out.add(Arrays.asList(toPlain(shape.get(node, "val")), links));
        }
        return out;
    }

    /** [[val, position of random in this list or null], ...] along next. */
    private static Object encodeRandomList(Object head) {
        Shape shape = Shape.of("Node");
        Map<Object, Long> position = new IdentityHashMap<>();
        List<Object> order = new ArrayList<>();
        for (Object node = head; node != null; node = shape.get(node, "next")) {
            if (order.size() >= MAX_NODES) throw new IllegalStateException("the returned linked list has more than 1,000,000 nodes (is there a cycle?)");
            position.put(node, (long) order.size());
            order.add(node);
        }
        List<Object> out = new ArrayList<>();
        for (int i = 0; i < order.size(); i++) {
            Object random = shape.get(order.get(i), "random");
            Long at = random == null ? null : position.get(random);
            if (random != null && at == null) throw new IllegalStateException("the random pointer of node " + i + " points outside the returned list");
            out.add(Arrays.asList(toPlain(shape.get(order.get(i), "val")), at));
        }
        return out;
    }

    /** nexttree: each depth's values, read along next from the level's leftmost node. */
    private static Object encodeLevels(Object root) {
        Shape shape = Shape.of("Node");
        List<Object> out = new ArrayList<>();
        if (root == null) return out;
        List<Object> leftmost = new ArrayList<>();
        int count = 0;
        List<Object> level = Collections.singletonList(root);
        while (!level.isEmpty()) {
            leftmost.add(level.get(0));
            count += level.size();
            if (count > MAX_NODES) throw new IllegalStateException("the returned tree has more than 1,000,000 nodes (is there a cycle?)");
            List<Object> below = new ArrayList<>();
            for (Object node : level) {
                Object left = shape.get(node, "left");
                Object right = shape.get(node, "right");
                if (left != null) below.add(left);
                if (right != null) below.add(right);
            }
            level = below;
        }
        for (Object first : leftmost) {
            List<Object> values = new ArrayList<>();
            for (Object node = first; node != null; node = shape.get(node, "next")) {
                if (values.size() >= count) throw new IllegalStateException("next pointers loop");
                values.add(toPlain(shape.get(node, "val")));
            }
            out.add(values);
        }
        return out;
    }

    /** multilevel: numbered depth-first from the head, next before child; then every prev must point back. */
    private static Object encodeMultilevel(Object head) {
        Shape shape = Shape.of("Node");
        List<Object> out = new ArrayList<>();
        if (head == null) return out;
        Map<Object, Long> number = new IdentityHashMap<>();
        List<Object> order = new ArrayList<>();
        Deque<Object> stack = new ArrayDeque<>();
        stack.push(head);
        while (!stack.isEmpty()) {
            Object node = stack.pop();
            if (number.containsKey(node)) continue;
            if (order.size() >= MAX_NODES) throw new IllegalStateException("the returned list has more than 1,000,000 nodes");
            number.put(node, (long) order.size());
            order.add(node);
            Object child = shape.get(node, "child");
            Object next = shape.get(node, "next");
            if (child != null) stack.push(child);
            if (next != null) stack.push(next);
        }
        for (Object node : order) {
            Object next = shape.get(node, "next");
            Object child = shape.get(node, "child");
            out.add(Arrays.asList(toPlain(shape.get(node, "val")), next == null ? null : number.get(next), child == null ? null : number.get(child)));
        }
        if (shape.get(head, "prev") != null) throw new IllegalStateException("the head's prev isn't null");
        for (int i = 0; i < order.size(); i++) {
            Object next = shape.get(order.get(i), "next");
            if (next != null && shape.get(next, "prev") != order.get(i)) {
                throw new IllegalStateException("prev of the node after position " + i + " doesn't point back to it");
            }
        }
        return out;
    }

    /** The values along forward; every node's back must point to the one before it, which also rules out a loop. */
    private static Object encodeChain(Object head, String back, String forward) {
        Shape shape = Shape.of("Node");
        List<Object> out = new ArrayList<>();
        if (head == null) return out;
        if (shape.get(head, back) != null) throw new IllegalStateException("the head's " + back + " isn't null");
        for (Object node = head; node != null; node = shape.get(node, forward)) {
            if (out.size() >= MAX_NODES) throw new IllegalStateException("the returned list has more than 1,000,000 nodes");
            out.add(toPlain(shape.get(node, "val")));
            Object after = shape.get(node, forward);
            if (after != null && shape.get(after, back) != node) {
                throw new IllegalStateException(back + " of the node after position " + (out.size() - 1) + " doesn't point back to it");
            }
        }
        return out;
    }

    /** A leaf is 1 or 0 (its val); an inner node [topLeft, topRight, bottomLeft, bottomRight]. */
    private static Object encodeQuad(Shape shape, Object node, int depth) {
        if (node == null) return null;
        if (depth > MAX_DEPTH) throw new IllegalStateException("the returned quad tree is more than " + MAX_DEPTH + " levels deep (is there a cycle?)");
        if (Boolean.TRUE.equals(shape.get(node, "isLeaf"))) return Boolean.TRUE.equals(shape.get(node, "val")) ? 1L : 0L;
        List<Object> out = new ArrayList<>(4);
        for (String quadrant : QUADRANTS) {
            Object child = shape.get(node, quadrant);
            if (child == null) throw new IllegalStateException("an internal node is missing a child");
            out.add(encodeQuad(shape, child, depth + 1));
        }
        return out;
    }

    private static Object encodeNested(Shape shape, Object x, int depth) {
        if (x == null) return null;
        if (depth > MAX_DEPTH) throw new IllegalStateException("the returned nested list is more than " + MAX_DEPTH + " levels deep (is there a cycle?)");
        if (Boolean.TRUE.equals(shape.call(x, "isInteger"))) return toPlain(shape.call(x, "getInteger"));
        List<Object> out = new ArrayList<>();
        for (Object item : items(shape.call(x, "getList"))) out.add(encodeNested(shape, item, depth + 1));
        return out;
    }

    // ------------------------------------------------------------------ errors

    /** The candidate's other files, from the spec. Empty for a run of one file. */
    private static final Set<String> PROJECT_FILES = new HashSet<>();

    private static CaseFailure failure(Throwable t, String sourceFile, List<Object> partial) {
        if (t instanceof ExceptionInInitializerError && t.getCause() != null) t = t.getCause();
        return new CaseFailure(describe(t, sourceFile), t instanceof OutOfMemoryError ? "memory" : "exception", partial);
    }

    private static String describe(Throwable t, String sourceFile) {
        String name = t.getClass().getSimpleName().isEmpty() ? t.getClass().getName() : t.getClass().getSimpleName();
        String message = t.getMessage() == null ? name : name + ": " + t.getMessage();
        // The deepest frame in any project file. Project files are flat, so a frame's base name is the whole path.
        for (StackTraceElement frame : t.getStackTrace()) {
            String file = frame.getFileName();
            if (frame.getLineNumber() <= 0) continue;
            if (sourceFile.equals(file)) return message + " (line " + frame.getLineNumber() + ")";
            if (PROJECT_FILES.contains(file)) return message + " (" + file + " line " + frame.getLineNumber() + ")";
        }
        return message;
    }

    private static String stackTrace(Throwable t) {
        StringWriter out = new StringWriter();
        t.printStackTrace(new PrintWriter(out));
        String text = out.toString();
        return text.length() > 2000 ? text.substring(0, 2000) : text;
    }

    private static Map<String, Object> fatal(String kind, String message) {
        Map<String, Object> record = new LinkedHashMap<>();
        record.put("event", "fatal");
        record.put("kind", kind);
        record.put("message", message);
        return record;
    }

    @SuppressWarnings("unchecked")
    private static Map<String, Object> asObject(Object v) {
        if (v instanceof Map) return (Map<String, Object>) v;
        throw new IllegalArgumentException("expected a JSON object, got " + Json.write(v));
    }

    @SuppressWarnings("unchecked")
    private static List<Object> asArray(Object v) {
        if (v instanceof List) return (List<Object>) v;
        throw new IllegalArgumentException("expected a JSON array, got " + Json.write(v));
    }

    /**
     * A kind's class, reached only by reflection: it is copied in only for a question that uses it, and
     * the candidate may declare their own.
     */
    private static final class Shape {
        private static final Map<String, Shape> ALL = new HashMap<>();
        private final Class<?> cls;
        private final Map<String, Field> fields = new HashMap<>();
        private final Map<String, Method> methods = new HashMap<>();
        private final Map<List<Class<?>>, Constructor<?>> constructors = new HashMap<>();

        private Shape(Class<?> cls) { this.cls = cls; }

        static Shape of(String className) {
            Shape shape = ALL.get(className);
            if (shape == null) {
                try {
                    shape = new Shape(Class.forName(className));
                } catch (ClassNotFoundException e) {
                    throw new IllegalStateException("no class named " + className + " is defined");
                }
                ALL.put(className, shape);
            }
            return shape;
        }

        /** By the constructor without arguments, or else the one taking just a value. */
        Object make() {
            for (Constructor<?> c : cls.getDeclaredConstructors()) {
                if (c.getParameterCount() == 0) return construct(new Class<?>[0]);
            }
            for (Constructor<?> c : cls.getDeclaredConstructors()) {
                if (c.getParameterCount() != 1) continue;
                Class<?> t = c.getParameterTypes()[0];
                return construct(new Class<?>[] {t}, t.isPrimitive() ? Array.get(Array.newInstance(t, 1), 0) : null);
            }
            throw new IllegalStateException(cls.getName() + " needs a constructor without arguments");
        }

        Object make(Object val) {
            Object node = make();
            setJson(node, "val", val);
            return node;
        }

        Object construct(Class<?>[] types, Object... args) {
            try {
                List<Class<?>> key = Arrays.asList(types);
                Constructor<?> c = constructors.get(key);
                if (c == null) {
                    c = cls.getDeclaredConstructor(types);
                    c.setAccessible(true);
                    constructors.put(key, c);
                }
                return c.newInstance(args);
            } catch (InvocationTargetException e) {
                throw new TestDataError("test data: " + e.getCause().getMessage());
            } catch (ReflectiveOperationException e) {
                throw new IllegalStateException(cls.getName() + " can't be made: " + e);
            }
        }

        Object call(Object target, String name, Object... args) {
            Method m = methods.get(name);
            if (m == null) {
                m = findMethod(cls, name, args.length);
                if (m == null) throw new IllegalStateException(cls.getName() + " has no method " + name);
                methods.put(name, m);
            }
            try {
                return m.invoke(target, args);
            } catch (InvocationTargetException e) {
                if (e.getCause() instanceof RuntimeException) throw (RuntimeException) e.getCause();
                throw new IllegalStateException(e.getCause());
            } catch (IllegalAccessException e) {
                throw new IllegalStateException(e);
            }
        }

        /** target null: a static field. */
        Object get(Object target, String name) { return read(field(name), target); }

        void set(Object target, String name, Object value) {
            try {
                field(name).set(target, value);
            } catch (IllegalAccessException e) {
                throw new IllegalStateException(e);
            }
        }

        /** A JSON value converted to the field's declared type. */
        void setJson(Object target, String name, Object json) { set(target, name, fromJson(json, field(name).getGenericType())); }

        void setList(Object target, String name, List<Object> items) { set(target, name, container(field(name).getGenericType(), items)); }

        static Object read(Field f, Object target) {
            try {
                return f.get(target);
            } catch (IllegalAccessException e) {
                throw new IllegalStateException(e);
            }
        }

        private Field field(String name) {
            Field f = fields.get(name);
            if (f == null) {
                for (Class<?> c = cls; c != null && f == null; c = c.getSuperclass()) {
                    try {
                        f = c.getDeclaredField(name);
                    } catch (NoSuchFieldException e) {
                        // Look in the superclass.
                    }
                }
                if (f == null) throw new IllegalStateException(cls.getName() + " has no field " + name);
                f.setAccessible(true);
                fields.put(name, f);
            }
            return f;
        }
    }

    /** iterator: the values, through java.util.Iterator. */
    private static final class ValuesIterator implements Iterator<Integer> {
        private final List<Integer> values;
        private int next;

        ValuesIterator(List<Integer> values) { this.values = values; }

        @Override public boolean hasNext() { return next < values.size(); }

        @Override public Integer next() {
            if (next >= values.size()) throw new NoSuchElementException("next() called with no elements left");
            return values.get(next++);
        }
    }

    /** The test itself is wrong (a reference to no node, an unknown formula): an internal error. */
    private static final class TestDataError extends RuntimeException {
        TestDataError(String message) { super(message, null, false, false); }
    }

    private static final class CaseFailure extends Exception {
        String text;
        final String kind;
        final List<Object> partial;

        CaseFailure(String text, String kind, List<Object> partial) {
            super(text, null, false, false);
            this.text = text;
            this.kind = kind;
            this.partial = partial == null ? null : new ArrayList<>(partial);
        }
    }

    /** Collects what the candidate prints during one test, up to a limit. */
    private static final class Capture extends OutputStream {
        private final ByteArrayOutputStream bytes = new ByteArrayOutputStream();
        private final int limit;
        private boolean truncated;

        Capture(int limit) { this.limit = limit; }

        @Override public synchronized void write(int b) {
            if (bytes.size() < limit) bytes.write(b);
            else truncated = true;
        }

        @Override public synchronized void write(byte[] b, int off, int len) {
            int n = Math.max(0, Math.min(len, limit - bytes.size()));
            bytes.write(b, off, n);
            if (n < len) truncated = true;
        }

        synchronized String text() { return new String(bytes.toByteArray(), StandardCharsets.UTF_8); }
        synchronized boolean truncated() { return truncated; }
        synchronized void reset() { bytes.reset(); truncated = false; }
    }

    private static final class Emitter {
        private final OutputStream out;

        Emitter(OutputStream out) { this.out = out; }

        synchronized void emit(Map<String, Object> record) throws IOException {
            out.write((Json.write(record) + "\n").getBytes(StandardCharsets.UTF_8));
            out.flush();
        }
    }

    /** Just enough JSON: objects, arrays, strings, integers (as Long), doubles, booleans, null. */
    private static final class Json {
        private final String text;
        private int pos;

        private Json(String text) { this.text = text; }

        static Object parse(String text) {
            Json parser = new Json(text);
            Object value = parser.value();
            parser.skipSpace();
            if (parser.pos != text.length()) throw parser.error("trailing characters");
            return value;
        }

        static String write(Object v) {
            StringBuilder out = new StringBuilder();
            write(out, v);
            return out.toString();
        }

        private static void write(StringBuilder out, Object v) {
            if (v == null) {
                out.append("null");
            } else if (v instanceof Boolean || v instanceof Long || v instanceof Integer) {
                out.append(v);
            } else if (v instanceof Double) {
                double d = (Double) v;
                if (Double.isNaN(d) || Double.isInfinite(d)) writeString(out, String.valueOf(d));
                else out.append(Double.toString(d));
            } else if (v instanceof String) {
                writeString(out, (String) v);
            } else if (v instanceof List) {
                out.append('[');
                boolean first = true;
                for (Object item : (List<?>) v) {
                    if (!first) out.append(',');
                    first = false;
                    write(out, item);
                }
                out.append(']');
            } else if (v instanceof Map) {
                out.append('{');
                boolean first = true;
                for (Map.Entry<?, ?> e : ((Map<?, ?>) v).entrySet()) {
                    if (!first) out.append(',');
                    first = false;
                    writeString(out, String.valueOf(e.getKey()));
                    out.append(':');
                    write(out, e.getValue());
                }
                out.append('}');
            } else {
                writeString(out, String.valueOf(v));
            }
        }

        private static void writeString(StringBuilder out, String s) {
            out.append('"');
            for (int i = 0; i < s.length(); i++) {
                char c = s.charAt(i);
                switch (c) {
                    case '"': out.append("\\\""); break;
                    case '\\': out.append("\\\\"); break;
                    case '\n': out.append("\\n"); break;
                    case '\r': out.append("\\r"); break;
                    case '\t': out.append("\\t"); break;
                    default:
                        if (c < 0x20) {
                            out.append(String.format("\\u%04x", (int) c));
                        } else if (Character.isSurrogate(c) && !validSurrogate(s, i)) {
                            // Half a pair isn't text, and JSON readers reject its escape.
                            out.append('�');
                        } else {
                            out.append(c);
                        }
                }
            }
            out.append('"');
        }

        private static boolean validSurrogate(String s, int i) {
            char c = s.charAt(i);
            if (Character.isHighSurrogate(c)) return i + 1 < s.length() && Character.isLowSurrogate(s.charAt(i + 1));
            return i > 0 && Character.isHighSurrogate(s.charAt(i - 1));
        }

        private Object value() {
            skipSpace();
            if (pos >= text.length()) throw error("unexpected end of input");
            char c = text.charAt(pos);
            switch (c) {
                case '{': return object();
                case '[': return array();
                case '"': return string();
                case 't': return literal("true", Boolean.TRUE);
                case 'f': return literal("false", Boolean.FALSE);
                case 'n': return literal("null", null);
                default: return number();
            }
        }

        private Map<String, Object> object() {
            Map<String, Object> out = new LinkedHashMap<>();
            pos++;
            skipSpace();
            if (peek() == '}') {
                pos++;
                return out;
            }
            while (true) {
                skipSpace();
                String key = string();
                skipSpace();
                expect(':');
                out.put(key, value());
                skipSpace();
                if (peek() == ',') {
                    pos++;
                } else {
                    expect('}');
                    return out;
                }
            }
        }

        private List<Object> array() {
            List<Object> out = new ArrayList<>();
            pos++;
            skipSpace();
            if (peek() == ']') {
                pos++;
                return out;
            }
            while (true) {
                out.add(value());
                skipSpace();
                if (peek() == ',') {
                    pos++;
                } else {
                    expect(']');
                    return out;
                }
            }
        }

        private String string() {
            expect('"');
            StringBuilder out = new StringBuilder();
            while (true) {
                if (pos >= text.length()) throw error("unterminated string");
                char c = text.charAt(pos++);
                if (c == '"') return out.toString();
                if (c != '\\') {
                    out.append(c);
                    continue;
                }
                char e = text.charAt(pos++);
                switch (e) {
                    case 'n': out.append('\n'); break;
                    case 't': out.append('\t'); break;
                    case 'r': out.append('\r'); break;
                    case 'b': out.append('\b'); break;
                    case 'f': out.append('\f'); break;
                    case 'u': out.append((char) Integer.parseInt(text.substring(pos, pos + 4), 16)); pos += 4; break;
                    default: out.append(e);
                }
            }
        }

        private Object number() {
            int begin = pos;
            boolean fractional = false;
            while (pos < text.length()) {
                char c = text.charAt(pos);
                if (c == '.' || c == 'e' || c == 'E') fractional = true;
                else if (!(c == '-' || c == '+' || (c >= '0' && c <= '9'))) break;
                pos++;
            }
            String token = text.substring(begin, pos);
            if (token.isEmpty()) throw error("unexpected character");
            if (!fractional) {
                try {
                    return Long.parseLong(token);
                } catch (NumberFormatException tooBig) {
                    return Double.parseDouble(token);
                }
            }
            return Double.parseDouble(token);
        }

        private Object literal(String word, Object value) {
            if (!text.startsWith(word, pos)) throw error("unexpected token");
            pos += word.length();
            return value;
        }

        private char peek() { return pos < text.length() ? text.charAt(pos) : '\0'; }

        private void expect(char c) {
            if (peek() != c) throw error("expected '" + c + "'");
            pos++;
        }

        private void skipSpace() {
            while (pos < text.length() && Character.isWhitespace(text.charAt(pos))) pos++;
        }

        private IllegalArgumentException error(String what) {
            return new IllegalArgumentException("bad JSON at offset " + pos + ": " + what);
        }
    }
}
