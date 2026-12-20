import com.sun.jdi.*;
import com.sun.jdi.connect.Connector;
import com.sun.jdi.connect.ListeningConnector;
import com.sun.jdi.event.*;
import com.sun.jdi.request.*;
import com.sun.source.tree.CompilationUnitTree;
import com.sun.source.util.JavacTask;
import com.sun.source.util.Trees;
import java.io.File;
import java.io.IOException;
import java.nio.charset.StandardCharsets;
import java.nio.file.Files;
import java.nio.file.Path;
import java.nio.file.Paths;
import java.util.*;
import java.util.regex.Pattern;
import javax.tools.Diagnostic;
import javax.tools.DiagnosticCollector;
import javax.tools.JavaCompiler;
import javax.tools.JavaFileObject;
import javax.tools.StandardJavaFileManager;
import javax.tools.ToolProvider;

/**
 * The step recorder for Java: runs the learner's Java code on one input and writes what each line did, as a
 * trace (formats/trace.schema.json), the same trace recorder.py writes for Python.
 *
 * <pre>java OpenGrindRecorder SPEC OUT</pre>
 *
 * <p>SPEC is the app's JSON (TraceRecorder+Java.swift): the JDK, the port the sandbox lets the two processes talk on, and the
 * records, each a folder the app has filled as the runner fills a test run's (the learner's Solution.java with its imports, or a
 * class question's file named after its class, and the harness's spec of one test). OUT is a list of answers, one for each record, as recorder.py writes them: {"trace": ..., "actual":
 * ...} or {"refused": {"code", "why"}}.
 *
 * <p>How: this program compiles the learner's file in its own process with javac's API (javax.tools), which also gives the
 * syntax (com.sun.source.tree). Meanwhile the runner's harness, OpenGrindHarness, starts in a second JVM under the JDK's own
 * debugger interface (JDI, module jdk.jdi), suspended until the classes are ready: the judged run, decoding and encoding as a
 * test does. A breakpoint stands on every line of the learner's file that starts a statement, and method entry and exit
 * events, filtered to the learner's classes, give the calls; nothing else stops, so the harness runs at full speed. At each
 * line the top call's variables and every object they reach are read through JDI and compared with what was written before,
 * as recorder.py does with Python's frames. A class question's run is its whole test: from the first call into the class to
 * the end of the test's last call, each call the harness makes a call at the bottom of the stack.
 */
public final class OpenGrindRecorder {
    static final Map<String, Long> LIMITS = Map.of("frames", 2000L, "items", 256L, "depth", 200L, "objects", 256L, "work", 3_000_000L);
    static final Set<String> UNWALKED = Set.of("mountain", "master", "formula", "iterator", "matrix", "pages", "reader", "sea",
        "gridmaster", "robot", "nested", "badversion", "guessgame", "rand7", "read4", "readbuf");
    static final List<String> KEY_ORDER = List.of("line", "enter", "loop", "of", "new", "set", "del", "read", "exit", "error");
    static final Pattern PATH = Pattern.compile("(?:[A-Za-z]:)?(?:/[\\w.\\-~+@]+){2,}/?|(?:[\\w.\\-]+/){2,}[\\w.\\-]*");

    /** The run is refused: code is one of recorder.py's (unsupported, too-long, too-big, too-slow, too-deep, error). */
    static final class Refusal extends RuntimeException {
        final String code, why;
        Refusal(String code, String why) { super(code + ": " + why, null, false, false); this.code = code; this.why = why; }
    }

    /** A place the recorder will not work out from what it has written. */
    static final class Unsafe extends Exception {
        Unsafe() { super(null, null, false, false); }
    }
    static final Unsafe UNSAFE = new Unsafe();

    public static void main(String[] argv) throws Exception {
        @SuppressWarnings("unchecked")
        Map<String, Object> spec = (Map<String, Object>) RecorderJson.parse(Files.readString(Paths.get(argv[0])));
        List<Object> answers = new ArrayList<>();
        ListeningConnector connector = null;
        Map<String, Connector.Argument> arguments = null;
        for (Connector c : Bootstrap.virtualMachineManager().listeningConnectors()) {
            if (c.name().equals("com.sun.jdi.SocketListen")) connector = (ListeningConnector) c;
        }
        if (connector != null) {
            arguments = connector.defaultArguments();
            arguments.get("port").setValue(String.valueOf(spec.get("port")));
            arguments.get("localAddress").setValue("127.0.0.1");
            arguments.get("timeout").setValue("10000");
        }
        for (Object one : (List<?>) spec.get("records")) {
            @SuppressWarnings("unchecked")
            Map<String, Object> record = (Map<String, Object>) one;
            long started = System.nanoTime();
            Map<String, Object> answer;
            try {
                if (connector == null) throw new Refusal("error", "this JDK has no socket debugger connector");
                answer = new Run(spec, record, connector, arguments).record();
            } catch (Refusal r) {
                answer = refused(r.code, r.why);
            } catch (VMDisconnectedException e) {
                answer = refused("error", "the run ended early");
            } catch (Exception | Error e) {
                // A fault of the recorder itself: that record is refused, the others still answered.
                answer = refused("error", "the recorder failed: " + e);
            }
            if (answer.containsKey("trace")) answer.put("seconds", Math.round((System.nanoTime() - started) / 1e6) / 1000.0);
            answers.add(answer);
        }
        Files.writeString(Paths.get(argv[1]), RecorderJson.write(answers), StandardCharsets.UTF_8);
        System.exit(0);
    }

    static Map<String, Object> refused(String code, String why) {
        Map<String, Object> r = new LinkedHashMap<>();
        r.put("code", code);
        r.put("why", why.length() > 300 ? why.substring(0, 300) : why);
        Map<String, Object> out = new LinkedHashMap<>();
        out.put("refused", r);
        return out;
    }

    /** Class: message as the trace holds it: the first line of the message, no path, at most 200 characters. */
    static String errorText(String className, String message) {
        String simple = className.substring(className.lastIndexOf('.') + 1);
        simple = simple.substring(simple.lastIndexOf('$') + 1);
        String m = message == null ? "" : String.join(" ", message.split("\n", -1)[0].trim().split("\\s+")).trim();
        m = PATH.matcher(m).replaceAll("a file");
        String text = m.isEmpty() ? simple : simple + ": " + m;
        return text.length() > 200 ? text.substring(0, 200) : text;
    }

    /** The instructions a backward jump goes to: where each loop tests whether to go round again. */
    static List<Long> backEdgeTargets(byte[] code) {
        List<Long> out = new ArrayList<>();
        int pc = 0;
        while (pc < code.length) {
            int op = code[pc] & 0xff;
            int length;
            if ((op >= 0x99 && op <= 0xa8) || op == 0xc6 || op == 0xc7) {
                int offset = (short) (((code[pc + 1] & 0xff) << 8) | (code[pc + 2] & 0xff));
                if (offset < 0 && op != 0xa8) out.add((long) (pc + offset));
                length = 3;
            } else if (op == 0xc8 || op == 0xc9) {
                int offset = ((code[pc + 1] & 0xff) << 24) | ((code[pc + 2] & 0xff) << 16) | ((code[pc + 3] & 0xff) << 8) | (code[pc + 4] & 0xff);
                if (offset < 0 && op == 0xc8) out.add((long) (pc + offset));
                length = 5;
            } else if (op == 0xaa || op == 0xab) {
                int base = (pc + 4) & ~3;
                if (op == 0xaa) {
                    int low = readInt(code, base + 4), high = readInt(code, base + 8);
                    length = base + 12 + (high - low + 1) * 4 - pc;
                } else {
                    length = base + 8 + readInt(code, base + 4) * 8 - pc;
                }
            } else if (op == 0xc4) {
                length = (code[pc + 1] & 0xff) == 0x84 ? 6 : 4;
            } else {
                length = LENGTHS[op];
            }
            if (length <= 0) break;   // not an instruction this table knows: stop, and find no more
            pc += length;
        }
        return out;
    }

    static int readInt(byte[] code, int at) {
        return ((code[at] & 0xff) << 24) | ((code[at + 1] & 0xff) << 16) | ((code[at + 2] & 0xff) << 8) | (code[at + 3] & 0xff);
    }

    /** The length of each fixed-length instruction; 0 for one this table does not know. */
    static final int[] LENGTHS = new int[256];
    static {
        Arrays.fill(LENGTHS, 0, 0xca, 1);
        LENGTHS[0x10] = 2; LENGTHS[0x11] = 3; LENGTHS[0x12] = 2; LENGTHS[0x13] = 3; LENGTHS[0x14] = 3;
        for (int op = 0x15; op <= 0x19; op++) LENGTHS[op] = 2;
        for (int op = 0x36; op <= 0x3a; op++) LENGTHS[op] = 2;
        LENGTHS[0x84] = 3; LENGTHS[0xa9] = 2;
        for (int op = 0xb2; op <= 0xb8; op++) LENGTHS[op] = 3;
        LENGTHS[0xb9] = 5; LENGTHS[0xba] = 5; LENGTHS[0xbb] = 3; LENGTHS[0xbc] = 2; LENGTHS[0xbd] = 3;
        LENGTHS[0xc0] = 3; LENGTHS[0xc1] = 3; LENGTHS[0xc5] = 4;
    }

    // ================================================================== one record

    static final class Run {
        final Map<String, Object> spec, record;
        final ListeningConnector connector;
        final Map<String, Connector.Argument> arguments;
        final Path dir;
        final String entry;
        final boolean stops;
        /** A class question: the run is the whole test, the constructor and every call it makes, `calls` of them. */
        final boolean design;
        final int calls;
        final double seconds;
        RecorderCode code;
        VirtualMachine vm;
        Process process;

        Run(Map<String, Object> spec, Map<String, Object> record, ListeningConnector connector, Map<String, Connector.Argument> arguments) {
            this.spec = spec;
            this.record = record;
            this.connector = connector;
            this.arguments = arguments;
            this.dir = Paths.get((String) record.get("dir"));
            this.entry = (String) record.get("entry");
            this.stops = Boolean.TRUE.equals(record.get("stops"));
            @SuppressWarnings("unchecked")
            Map<String, Object> sig = (Map<String, Object>) record.get("signature");
            this.design = sig != null && "design".equals(sig.get("kind"));
            Object args = record.get("args");
            this.calls = design && args instanceof List<?> a && !a.isEmpty() && a.get(0) instanceof List<?> ops ? ops.size() : 0;
            @SuppressWarnings("unchecked")
            Map<String, Object> limits = (Map<String, Object>) record.getOrDefault("limits", Map.of());
            this.seconds = limits.get("seconds") instanceof Number n ? n.doubleValue() : 8.0;
        }

        Map<String, Object> record() throws Exception {
            reading();
            String args = RecorderJson.write(record.get("args"));
            if (args.length() > 64 * 1024) throw new Refusal("too-big", "the input is longer than 64 KB");
            // The debuggee starts while the code compiles. A listener of its own for each record: a record that ends before
            // its debuggee is accepted takes that debuggee's connection with it, and the next record can't accept it.
            connector.startListening(arguments);
            try {
                // The classes folder exists before the debuggee starts: a JVM drops a class path folder that isn't there when it
                // starts, and on a busy Mac it could start before the compile below had made it ("No class named Solution").
                Files.createDirectories(dir.resolve("classes"));
                process = launch();
                compile();
                vm = connector.accept(arguments);
                return new Recording(this).run();
            } finally {
                if (vm != null) try { vm.dispose(); } catch (Exception ignored) {}
                if (process != null) {
                    process.destroyForcibly();
                    try { process.waitFor(); } catch (InterruptedException ignored) {}
                }
                try { connector.stopListening(arguments); } catch (Exception ignored) {}
            }
        }

        /** The signature, or a refusal when the question hands over objects with state of their own: a function's parameters
         * and answer, or a class's constructor and methods. */
        @SuppressWarnings("unchecked")
        void reading() {
            Map<String, Object> sig = (Map<String, Object>) record.get("signature");
            List<String> types = new ArrayList<>();
            if ("function".equals(sig.get("kind"))) {
                Map<String, Object> f = (Map<String, Object>) sig.get("function");
                for (Object p : (List<Object>) f.get("params")) types.add((String) ((Map<String, Object>) p).get("type"));
                types.add((String) f.get("returns"));
            } else if ("design".equals(sig.get("kind"))) {
                Map<String, Object> d = (Map<String, Object>) sig.get("design");
                for (Object p : (List<Object>) d.getOrDefault("constructor", List.of())) types.add((String) ((Map<String, Object>) p).get("type"));
                for (Object m : (List<Object>) d.getOrDefault("methods", List.of())) {
                    Map<String, Object> method = (Map<String, Object>) m;
                    for (Object p : (List<Object>) method.getOrDefault("params", List.of())) types.add((String) ((Map<String, Object>) p).get("type"));
                    if (method.get("returns") instanceof String r) types.add(r);
                }
            } else {
                throw new Refusal("unsupported", "a " + sig.get("kind") + " question");
            }
            TreeSet<String> hit = new TreeSet<>();
            for (String t : types) {
                for (String word : t.split("[^A-Za-z0-9_]+")) if (UNWALKED.contains(word)) hit.add(word);
            }
            if (!hit.isEmpty()) throw new Refusal("unsupported", hit.first() + " is an object with state of its own");
        }

        Process launch() throws IOException {
            String javaHome = (String) spec.get("javaHome");
            List<String> command = new ArrayList<>(List.of(
                javaHome + "/bin/java",
                "-agentlib:jdwp=transport=dt_socket,server=n,suspend=y,address=127.0.0.1:" + spec.get("port"),
                "-XX:+UseSerialGC", "-XX:-UsePerfData", "-Xshare:auto", "-XX:TieredStopAtLevel=1",
                "-Xmx" + spec.get("memoryMB") + "m", "-Djava.io.tmpdir=" + dir, "-Dfile.encoding=UTF-8", "-Dstdout.encoding=UTF-8",
                "-cp", dir.resolve("classes") + File.pathSeparator + spec.get("harness"),
                "OpenGrindHarness", dir.resolve("spec.json").toString(), dir.resolve("results.jsonl").toString(), "0"));
            ProcessBuilder pb = new ProcessBuilder(command).directory(dir.toFile())
                .redirectOutput(dir.resolve("stdout.log").toFile()).redirectError(dir.resolve("stderr.log").toFile());
            pb.environment().put("JAVA_HOME", javaHome);
            return pb.start();
        }

        /** javac in this process: the classes, and the tree the frames are read with. */
        @SuppressWarnings("unchecked")
        void compile() throws IOException {
            JavaCompiler javac = ToolProvider.getSystemJavaCompiler();
            DiagnosticCollector<JavaFileObject> diagnostics = new DiagnosticCollector<>();
            Path out = dir.resolve("classes");
            Files.createDirectories(out);
            List<File> files = new ArrayList<>();
            for (Object name : (List<Object>) record.get("compile")) files.add(dir.resolve((String) name).toFile());
            try (StandardJavaFileManager fm = javac.getStandardFileManager(diagnostics, null, StandardCharsets.UTF_8)) {
                List<String> options = List.of("-g", "-proc:none", "-implicit:none", "-nowarn", "-Xlint:none", "-Xmaxerrs", "10",
                    "-encoding", "UTF-8", "-d", out.toString(), "-cp", String.valueOf(spec.get("harness")));
                JavacTask task = (JavacTask) javac.getTask(null, fm, diagnostics, options, null, fm.getJavaFileObjectsFromFiles(files));
                Trees trees = Trees.instance(task);
                Iterable<? extends CompilationUnitTree> units = task.parse();
                for (CompilationUnitTree unit : units) {
                    if (unit.getSourceFile().getName().endsWith(File.separator + source())) {
                        code = new RecorderCode(unit, trees.getSourcePositions());
                    }
                }
                boolean ok = true;
                try {
                    task.analyze();
                    task.generate();
                } catch (IllegalStateException e) {
                    ok = false;
                }
                for (Diagnostic<? extends JavaFileObject> d : diagnostics.getDiagnostics()) {
                    if (d.getKind() == Diagnostic.Kind.ERROR) {
                        String said = d.getMessage(Locale.ROOT).split("\n")[0];
                        throw new Refusal("error", "the code does not compile: " + said);
                    }
                }
                if (!ok) throw new Refusal("error", "the code does not compile");
            }
            if (code == null) throw new Refusal("error", "no " + source() + " to record");
        }

        /** The learner's file: Solution.java, or a class question's file named after its class (BuildProject.entryFile). */
        String source() { return design ? entry + ".java" : "Solution.java"; }
    }

    // ================================================================== the recording

    static final class Call {
        final Method method;
        final RecorderCode.MethodCode info;
        final int depth;                    // the thread's frame count while this call is the top frame
        ObjectReference self;
        boolean started;
        LinkedHashMap<String, Value> locals = new LinkedHashMap<>();
        Map<String, Object> seen = new LinkedHashMap<>();
        Integer lastLine;
        long lastIndex = -1;
        Map<String, Object> lineFrame;
        final Map<Integer, Integer> passes = new HashMap<>();
        final Map<Integer, Boolean> fresh = new HashMap<>();

        Call(Method method, RecorderCode.MethodCode info, int depth) { this.method = method; this.info = info; this.depth = depth; }
    }

    /** The frame being collected: the line has started and its effects have not been written yet. */
    static final class Pending {
        final Map<String, Object> frame;
        final Call call;
        final List<Object[]> stores;   // ["name", name, loop] or ["place", text, loop]
        final List<String> reads;
        final boolean real;

        Pending(Map<String, Object> frame, Call call, List<Object[]> stores, List<String> reads, boolean real) {
            this.frame = frame; this.call = call; this.stores = stores; this.reads = reads; this.real = real;
        }
    }

    /** An object's content as the trace writes it. */
    static final class Content {
        final String kind;
        List<Object> items;
        List<Object[]> entries;
        String type;
        LinkedHashMap<String, Object> fields;

        Content(String kind) { this.kind = kind; }

        Map<String, Object> json() {
            Map<String, Object> out = new LinkedHashMap<>();
            out.put("kind", kind);
            switch (kind) {
                case "list", "set" -> out.put("items", items);
                case "map" -> {
                    List<Object> es = new ArrayList<>();
                    for (Object[] e : entries) es.add(Arrays.asList(e));
                    out.put("entries", es);
                }
                default -> {
                    out.put("type", type);
                    out.put("fields", fields);
                }
            }
            return out;
        }
    }

    static final class Recording {
        final Run run;
        final VirtualMachine vm;
        final RecorderCode code;
        final boolean stops;
        final Map<String, Long> limits = new HashMap<>(LIMITS);
        final Set<ReferenceType> learner = new HashSet<>();
        final Map<Method, RecorderCode.MethodCode> infos = new HashMap<>();
        final Map<Method, Map<Long, Integer>> loopTests = new HashMap<>();   // a one-line loop's test instruction -> the loop
        final List<EventRequest> requests = new ArrayList<>();
        ExceptionRequest exceptions;

        // values
        final Map<Long, String> ids = new HashMap<>();
        int nextId = 1;
        final Map<String, Content> heap = new HashMap<>();
        final Map<String, LinkedHashMap<String, Object>> order = new HashMap<>();   // set id -> its members in the order they came
        final Map<Long, Object> immutable = new HashMap<>();                       // String and boxed values, by object id
        final Map<ReferenceType, String> kinds = new HashMap<>();
        long work;

        // the run
        final List<Map<String, Object>> frames = new ArrayList<>();
        final Deque<Call> stack = new ArrayDeque<>();
        final List<String> entered = new ArrayList<>();
        Pending pending;
        boolean active, finished;
        long started;
        ThreadReference thread;
        Object exitValue;
        Map<String, Object> raised;      // the frame an error stands on
        String raisedText;
        Map<String, Object> stopped;     // that frame, when the error ended the run
        volatile Refusal timedOut;

        Recording(Run run) {
            this.run = run;
            this.vm = run.vm;
            this.code = run.code;
            this.stops = run.stops;
        }

        Map<String, Object> run() throws Exception {
            ClassPrepareRequest prepare = vm.eventRequestManager().createClassPrepareRequest();
            prepare.addSourceNameFilter(run.source());
            prepare.setSuspendPolicy(EventRequest.SUSPEND_EVENT_THREAD);
            prepare.enable();
            Thread watchdog = new Thread(this::watch, "recorder-watchdog");
            watchdog.setDaemon(true);
            watchdog.start();
            Refusal refusal = null;
            try {
                loop();
            } catch (Refusal r) {
                refusal = r;
            } catch (VMDisconnectedException e) {
                // the debuggee ended: what it said, below
            } finally {
                finished = true;
            }
            if (timedOut != null) refusal = timedOut;
            if (refusal != null) {
                kill();
                throw refusal;
            }
            // A run that stopped at an error ends here; else the debuggee has written its result and ended.
            if (stopped != null) kill();
            return answer();
        }

        void kill() {
            try { vm.exit(1); } catch (Exception ignored) {}
            run.process.destroyForcibly();
        }

        void watch() {
            long launched = System.nanoTime();
            while (!finished) {
                try { Thread.sleep(20); } catch (InterruptedException e) { return; }
                long now = System.nanoTime();
                if (active && now - started > (long) ((run.seconds + 0.5) * 1e9)) {
                    timedOut = new Refusal("too-slow", "longer than " + words(run.seconds) + " s");
                } else if (!active && now - launched > 15_000_000_000L) {
                    timedOut = new Refusal("error", "the run did not start");
                }
                if (timedOut != null) {
                    run.process.destroyForcibly();
                    return;
                }
            }
        }

        // ------------------------------------------------------------------ events

        void loop() throws Exception {
            EventQueue queue = vm.eventQueue();
            boolean quiet = false;
            while (true) {
                EventSet set = queue.remove();
                List<Event> events = new ArrayList<>();
                for (Event e : set) events.add(e);
                // entries first, then lines, then exits: at a method's first instruction its entry and its first line come together
                events.sort(Comparator.comparingInt(e -> e instanceof MethodEntryEvent ? 0 : e instanceof MethodExitEvent ? 2 : 1));
                for (Event e : events) {
                    if (e instanceof VMDeathEvent || e instanceof VMDisconnectEvent) return;
                    if (stopped != null || doneEntry) continue;
                    if (e instanceof ClassPrepareEvent c) prepared(c.referenceType(), c.thread());
                    else if (e instanceof MethodEntryEvent m) entry(m);
                    else if (e instanceof BreakpointEvent b) line(b);
                    else if (e instanceof MethodExitEvent m) exit(m);
                    else if (e instanceof ExceptionEvent x) exception(x);
                }
                if (stopped != null) return;
                if (doneEntry && !quiet) {
                    // The learner's call is over: the harness encodes the answer and ends at full speed.
                    quiet = true;
                    vm.eventRequestManager().deleteEventRequests(new ArrayList<>(vm.eventRequestManager().breakpointRequests()));
                    vm.eventRequestManager().deleteEventRequests(new ArrayList<>(vm.eventRequestManager().methodEntryRequests()));
                    vm.eventRequestManager().deleteEventRequests(new ArrayList<>(vm.eventRequestManager().methodExitRequests()));
                    vm.eventRequestManager().deleteEventRequests(new ArrayList<>(vm.eventRequestManager().exceptionRequests()));
                    vm.eventRequestManager().deleteEventRequests(new ArrayList<>(vm.eventRequestManager().classPrepareRequests()));
                }
                set.resume();
            }
        }

        boolean doneEntry;

        void prepared(ReferenceType type, ThreadReference by) {
            learner.add(type);
            EventRequestManager erm = vm.eventRequestManager();
            for (Method m : type.methods()) {
                if (m.isAbstract() || m.isNative() || m.isSynthetic() || m.name().startsWith("lambda$")) continue;
                List<Location> locations;
                try { locations = m.allLineLocations(); } catch (AbsentInformationException e) { continue; }
                if (locations.isEmpty()) continue;
                RecorderCode.MethodCode info = code.method(m.name(), locations.get(0).lineNumber());
                if (info == null) {
                    int least = Integer.MAX_VALUE;
                    for (Location l : locations) least = Math.min(least, l.lineNumber());
                    info = code.method(m.name(), least);
                }
                if (info == null) continue;
                infos.put(m, info);
                Set<Long> placed = new HashSet<>();
                for (Location l : locations) {
                    if (!info.statements.contains(l.lineNumber())) continue;
                    BreakpointRequest b = erm.createBreakpointRequest(l);
                    b.setSuspendPolicy(EventRequest.SUSPEND_EVENT_THREAD);
                    b.enable();
                    requests.add(b);
                    placed.add(l.codeIndex());
                }
                // A loop written on one line has one line entry, so its passes would be one frame. The instruction its
                // back edge jumps to (the loop's test) gets a breakpoint of its own: each look at the test is a frame.
                Map<Long, Integer> tests = new HashMap<>();
                if (vm.canGetBytecodes()) {
                    for (long target : backEdgeTargets(m.bytecodes())) {
                        Location at = m.locationOfCodeIndex(target);
                        if (at == null) continue;
                        int line = at.lineNumber(), only = -1, count = 0;
                        for (int i = 0; i < info.loops.size(); i++) {
                            int[] loop = info.loops.get(i);
                            if (loop[0] == line) { count++; if (loop[1] == line) only = i; }
                        }
                        if (count != 1 || only < 0) continue;
                        tests.put(target, only);
                        if (placed.add(target)) {
                            BreakpointRequest b = erm.createBreakpointRequest(at);
                            b.setSuspendPolicy(EventRequest.SUSPEND_EVENT_THREAD);
                            b.enable();
                            requests.add(b);
                        }
                    }
                }
                loopTests.put(m, tests);
            }
            MethodEntryRequest in = erm.createMethodEntryRequest();
            in.addClassFilter(type);
            in.setSuspendPolicy(EventRequest.SUSPEND_EVENT_THREAD);
            in.enable();
            requests.add(in);
            MethodExitRequest out = erm.createMethodExitRequest();
            out.addClassFilter(type);
            out.setSuspendPolicy(EventRequest.SUSPEND_EVENT_THREAD);
            out.enable();
            requests.add(out);
        }

        void check() {
            if (timedOut != null) throw timedOut;
            if (System.nanoTime() - started > (long) (run.seconds * 1e9)) throw new Refusal("too-slow", "longer than " + words(run.seconds) + " s");
        }

        void entry(MethodEntryEvent e) throws Exception {
            Method m = e.method();
            RecorderCode.MethodCode info = infos.get(m);
            if (!active) {
                // A class's run begins at the first call into the class, its constructor, written or not.
                boolean starts = run.design ? !m.isStaticInitializer() && m.declaringType().name().equals(entry())
                    : info != null && m.name().equals(entry()) && m.declaringType().name().equals("Solution");
                if (doneEntry || !starts) return;
                active = true;
                started = System.nanoTime();
                thread = e.thread();
                exceptions = vm.eventRequestManager().createExceptionRequest(null, true, true);
                exceptions.addThreadFilter(thread);
                exceptions.setSuspendPolicy(EventRequest.SUSPEND_EVENT_THREAD);
                exceptions.enable();
            }
            if (info == null || e.thread() != thread) return;   // a constructor the code did not write, a bridge
            if (stack.size() >= limits.get("depth")) throw new Refusal("too-deep", "more than " + limits.get("depth") + " calls on the stack");
            check();
            int depth = e.thread().frameCount();
            finish(List.of(), null, false, false, depth);
            Call call = new Call(m, info, depth);
            if (!m.isStatic()) call.self = e.thread().frame(0).thisObject();
            stack.push(call);
            String fn = fnName(m);
            if (!entered.contains(fn)) entered.add(fn);
        }

        String entry() { return run.entry; }

        String fnName(Method m) {
            if (m.isConstructor()) {
                String n = m.declaringType().name();
                return n.substring(Math.max(n.lastIndexOf('.'), n.lastIndexOf('$')) + 1);
            }
            return m.name();
        }

        void line(BreakpointEvent e) throws Exception {
            if (!active) return;
            check();
            Call call = stack.peek();
            if (call == null || !e.location().method().equals(call.method) || e.thread() != thread) return;
            int line = e.location().lineNumber();
            long index = e.location().codeIndex();
            // A line goes on where it was: a later instruction of the line it is on is no new frame.
            if (call.lastLine != null && call.lastLine == line && index > call.lastIndex && call.lineFrame != null) {
                call.lastIndex = index;
                return;
            }
            boolean first = !call.started;
            Map<String, Object> prev = call.lineFrame;
            boolean passed = false;
            Integer single = loopTests.getOrDefault(call.method, Map.of()).get(index);
            for (int i = 0; i < call.info.loops.size(); i++) {
                int[] loop = call.info.loops.get(i);
                int head = loop[0], b0 = loop[1], b1 = loop[2];
                if (b0 == head) {
                    // A loop on one line: a look at its test right after a look at its test began a pass in between.
                    if (line == head && (call.lastLine == null || call.lastLine != head)) call.fresh.put(i, true);
                    if (single != null && single == i && prev != null && call.lastLine != null && call.lastLine == head
                            && ((Number) prev.get("line")).intValue() == head) {
                        int n = call.fresh.getOrDefault(i, true) ? 0 : call.passes.getOrDefault(i, -1) + 1;
                        call.fresh.put(i, false);
                        call.passes.put(i, n);
                        passed = true;
                        prev.put("loop", (long) n);
                        if (i > 0) prev.put("of", (long) i);
                    }
                    continue;
                }
                if (line == head) call.fresh.put(i, !(call.lastLine != null && b0 <= call.lastLine && call.lastLine <= b1));
                if (prev != null && ((Number) prev.get("line")).intValue() == head && line != head && b0 <= line && line <= b1) {
                    int n = call.fresh.getOrDefault(i, true) ? 0 : call.passes.getOrDefault(i, -1) + 1;
                    call.fresh.put(i, false);
                    call.passes.put(i, n);
                    passed = true;
                    prev.put("loop", (long) n);
                    if (i > 0) prev.put("of", (long) i);
                }
            }
            StackFrame top = e.thread().frame(0);
            finish(List.of(), null, false, passed, top);
            Map<String, Object> frame = new LinkedHashMap<>();
            frame.put("line", (long) line);
            call.lastLine = line;
            call.lastIndex = index;
            call.lineFrame = frame;
            if (first) {
                call.started = true;
                Snapshot s = snapshot(List.of(), e.thread().frame(0));
                Map<String, Content> fresh = new LinkedHashMap<>();
                for (Map.Entry<String, Content> c : s.heap.entrySet()) if (!heap.containsKey(c.getKey())) fresh.put(c.getKey(), c.getValue());
                baseline(s);
                frame.put("enter", enterOf(call));
                if (!fresh.isEmpty()) frame.put("new", json(fresh));
            }
            List<Object[]> stores = new ArrayList<>();
            List<String> reads = new ArrayList<>();
            atLine(call, line, stores, reads);
            pending = new Pending(frame, call, stores, reads, true);
        }

        void exit(MethodExitEvent e) throws Exception {
            if (!active) return;
            Call call = stack.peek();
            if (call == null && run.design && e.thread() == thread && !e.method().isStaticInitializer()
                    && e.method().declaringType().name().equals(entry())) {
                endCall();   // a call of the class's that ran no code of its own (a constructor not written)
                return;
            }
            if (call == null || !e.method().equals(call.method) || e.thread() != thread) return;
            int depth = e.thread().frameCount();
            if (depth != call.depth) return;   // a call an error already took off
            if (!call.started) {
                // A call that ran no line of the code's own (a constructor of field defaults): what it made shows in the caller.
                stack.pop();
                if (stack.isEmpty()) endCall();
                else pendCaller();
                return;
            }
            check();
            Value returned = e.returnValue();
            if (pending == null || pending.call != call) {
                Map<String, Object> f = new LinkedHashMap<>();
                f.put("line", (long) (call.lastLine == null ? e.location().lineNumber() : call.lastLine));
                pending = new Pending(f, call, List.of(), List.of(), false);
            }
            Map<Object, Object> found = new LinkedHashMap<>();
            Object out = returned == null || returned instanceof VoidValue ? null : value(returned, found);
            List<Value> roots = returned == null || returned instanceof VoidValue ? List.of() : List.of(returned);
            finish(roots, out, true, false, e.thread().frame(0));
            stack.pop();
            if (stack.isEmpty()) {
                endCall();
                return;
            }
            pendCaller();
        }

        void pendCaller() {
            Call caller = stack.peek();
            if (caller == null) { pending = null; return; }
            Map<String, Object> f = new LinkedHashMap<>();
            f.put("line", (long) (caller.lastLine == null ? 0 : caller.lastLine));
            pending = caller.lastLine == null ? null : new Pending(f, caller, List.of(), List.of(), false);
        }

        /** A bottom call is over. A function's run ends with it; a class's goes on to the test's next call, and ends after its
         * last. */
        void endCall() {
            pending = null;
            if (run.design && ++callsDone < run.calls) return;
            active = false;
            doneEntry = true;
        }

        int callsDone;

        void exception(ExceptionEvent e) throws Exception {
            if (!active || e.thread() != thread || stack.isEmpty()) return;
            ObjectReference error = e.exception();
            String type = error.referenceType().name();
            List<StackFrame> fs = e.thread().frames();
            int catchAt = fs.size();
            Location c = e.catchLocation();
            if (c != null) {
                for (int i = 0; i < fs.size(); i++) {
                    if (fs.get(i).location().method().equals(c.method())) { catchAt = i; break; }
                }
            }
            List<Call> unwound = new ArrayList<>();
            for (Call call : stack) if (fs.size() - call.depth < catchAt) unwound.add(call);
            if (unwound.isEmpty()) return;   // caught before it left the call it began in
            if (type.equals("java.lang.OutOfMemoryError")) throw new Refusal("too-big", "the run holds too much memory");
            if (type.equals("java.lang.StackOverflowError")) throw new Refusal("too-deep", "the run nests deeper than the recorder allows");
            if (!stops) throw new Refusal("error", fnName(unwound.get(0).method) + " stopped with an error");
            Call top = stack.peek();
            boolean escapes = unwound.size() == stack.size();
            if (pending != null && pending.call == top && top.started) {
                Map<String, Object> f = pending.frame;
                f.put("error", "");
                finish(List.of(), null, false, false, fs.get(fs.size() - top.depth));
                raised = f;
                // Last: reading the message runs getMessage() in the debuggee, which leaves the frames read above stale.
                raisedText = errorText(type, message(error, e.thread()));
            }
            pending = null;
            for (int i = 0; i < unwound.size(); i++) stack.pop();
            if (escapes) {
                if (raised == null || frames.isEmpty() || frames.get(frames.size() - 1) != raised) {
                    throw new Refusal("error", fnName(top.method) + " stopped with an error");
                }
                raised.put("error", raisedText);
                stopped = raised;
            }
        }

        /** The error's message, as getMessage() gives it (a NullPointerException's helpful text too); a class of the code's own is
         * read, not run. */
        String message(ObjectReference error, ThreadReference t) {
            try {
                ClassType type = (ClassType) error.referenceType();
                boolean own = type.classLoader() != null && !type.name().startsWith("java.");
                if (!own) {
                    Method get = type.concreteMethodByName("getMessage", "()Ljava/lang/String;");
                    Value v = error.invokeMethod(t, get, List.of(), ObjectReference.INVOKE_SINGLE_THREADED);
                    return v == null ? null : ((StringReference) v).value();
                }
                Field f = type.fieldByName("detailMessage");
                Value v = f == null ? null : error.getValue(f);
                return v instanceof StringReference s ? s.value() : null;
            } catch (Exception x) {
                return null;
            }
        }

        // ------------------------------------------------------------------ the frame being collected

        final class Snapshot {
            final List<Object[]> names = new ArrayList<>();   // [call, LinkedHashMap<String, Object>]
            final Map<String, Content> heap = new LinkedHashMap<>();
        }

        /** Reads the variables of the call whose frame this is, then every started call's variables and every object they reach. */
        Snapshot snapshot(List<Value> roots, StackFrame frame) throws Exception {
            Call top = stack.peek();
            if (frame != null && top != null && top.started) readLocals(top, frame);
            Snapshot s = new Snapshot();
            Map<Object, Object> found = new LinkedHashMap<>();
            Iterator<Call> up = stack.descendingIterator();
            while (up.hasNext()) {
                Call call = up.next();
                if (!call.started) continue;
                LinkedHashMap<String, Object> now = new LinkedHashMap<>();
                for (Map.Entry<String, Value> v : call.locals.entrySet()) now.put(v.getKey(), value(v.getValue(), found));
                s.names.add(new Object[] {call, now});
            }
            for (Value r : roots) value(r, found);
            Deque<Object[]> todo = new ArrayDeque<>();
            for (Map.Entry<Object, Object> f : found.entrySet()) todo.add(new Object[] {f.getKey(), f.getValue()});
            while (!todo.isEmpty()) {
                Object[] next = todo.poll();
                String o = (String) next[0];
                if (s.heap.containsKey(o)) continue;
                Map<Object, Object> more = new LinkedHashMap<>();
                s.heap.put(o, content(o, (ObjectReference) next[1], more));
                if (s.heap.size() > limits.get("objects")) throw new Refusal("too-big", "more than " + limits.get("objects") + " objects at once");
                for (Map.Entry<Object, Object> m : more.entrySet()) if (!s.heap.containsKey(m.getKey())) todo.add(new Object[] {m.getKey(), m.getValue()});
            }
            return s;
        }

        void finish(List<Value> roots, Object exit, boolean hasExit, boolean loopsOk, int depth) throws Exception {
            Call top = stack.peek();
            StackFrame frame = top == null || !top.started ? null : thread.frame(depth - top.depth);
            finish(roots, exit, hasExit, loopsOk, frame);
        }

        /** Writes what the pending line did, as of now. A for loop's target counts as written only when a pass of it began. */
        void finish(List<Value> roots, Object exit, boolean hasExit, boolean loopsOk, StackFrame frame) throws Exception {
            Pending p = pending;
            pending = null;
            Snapshot s = snapshot(roots, frame);
            if (p == null) {
                baseline(s);
                return;
            }
            Map<String, Object> fr = p.frame;
            Map<String, Content> fresh = new LinkedHashMap<>();
            for (Map.Entry<String, Content> c : s.heap.entrySet()) if (!heap.containsKey(c.getKey())) fresh.put(c.getKey(), c.getValue());
            if (!fresh.isEmpty()) {
                @SuppressWarnings("unchecked")
                Map<String, Object> had = (Map<String, Object>) fr.getOrDefault("new", new LinkedHashMap<>());
                had.putAll(json(fresh));
                fr.put("new", had);
            }
            LinkedHashMap<String, Object> sets = new LinkedHashMap<>();
            List<String> dels = new ArrayList<>();
            for (Object[] n : s.names) {
                Call call = (Call) n[0];
                @SuppressWarnings("unchecked")
                Map<String, Object> now = (Map<String, Object>) n[1];
                for (Map.Entry<String, Object> v : now.entrySet()) {
                    if (!call.seen.containsKey(v.getKey()) || !same(call.seen.get(v.getKey()), v.getValue())) sets.put(v.getKey(), v.getValue());
                }
                for (String name : call.seen.keySet()) if (!now.containsKey(name)) dels.add(name);
            }
            for (Map.Entry<String, Content> c : s.heap.entrySet()) {
                if (heap.containsKey(c.getKey()) && !fresh.containsKey(c.getKey())) diff(c.getKey(), heap.get(c.getKey()), c.getValue(), sets, dels);
            }
            sameValueWrites(p, s, sets, loopsOk);
            if (!p.reads.isEmpty()) fr.put("read", new ArrayList<>(p.reads));
            if (!sets.isEmpty()) {
                @SuppressWarnings("unchecked")
                Map<String, Object> had = (Map<String, Object>) fr.getOrDefault("set", new LinkedHashMap<>());
                had.putAll(sets);
                fr.put("set", had);
            }
            if (!dels.isEmpty()) {
                @SuppressWarnings("unchecked")
                List<Object> had = (List<Object>) fr.getOrDefault("del", new ArrayList<>());
                had.addAll(dels);
                fr.put("del", had);
            }
            if (hasExit) fr.put("exit", exit);
            baseline(s);
            if (p.real || fr.containsKey("new") || fr.containsKey("set") || fr.containsKey("del") || fr.containsKey("exit")
                    || fr.containsKey("loop") || fr.containsKey("error")) {
                addFrame(fr);
            }
        }

        void addFrame(Map<String, Object> f) {
            if (frames.size() >= limits.get("frames")) throw new Refusal("too-long", "more than " + limits.get("frames") + " lines");
            frames.add(f);
        }

        @SuppressWarnings("unchecked")
        void baseline(Snapshot s) {
            for (Object[] n : s.names) ((Call) n[0]).seen = new LinkedHashMap<>((Map<String, Object>) n[1]);
            heap.putAll(s.heap);
        }

        static Map<String, Object> json(Map<String, Content> objects) {
            Map<String, Object> out = new LinkedHashMap<>();
            for (Map.Entry<String, Content> c : objects.entrySet()) out.put(c.getKey(), c.getValue().json());
            return out;
        }

        static String place(String o, Object key) {
            return o + "[" + RecorderJson.write(key) + "]";
        }

        static String keyText(Object key) { return RecorderJson.write(key); }

        void diff(String o, Content old, Content now, Map<String, Object> sets, List<String> dels) {
            switch (now.kind) {
                case "list" -> {
                    List<Object> a = old.items, b = now.items;
                    if (b.size() < a.size()) dels.add(o + "[" + b.size() + "]");
                    for (int i = 0; i < b.size(); i++) if (i >= a.size() || !same(a.get(i), b.get(i))) sets.put(o + "[" + i + "]", b.get(i));
                }
                case "set" -> {
                    for (Object m : now.items) if (old.items.stream().noneMatch(x -> same(m, x))) sets.put(place(o, m), true);
                    for (Object m : old.items) if (now.items.stream().noneMatch(x -> same(m, x))) dels.add(place(o, m));
                }
                case "map" -> {
                    Map<String, Object> before = new HashMap<>();
                    for (Object[] e : old.entries) before.put(keyText(e[0]), e[1]);
                    Set<String> seenKeys = new HashSet<>();
                    for (Object[] e : now.entries) {
                        String t = keyText(e[0]);
                        seenKeys.add(t);
                        if (!before.containsKey(t) || !same(before.get(t), e[1])) sets.put(place(o, e[0]), e[1]);
                    }
                    for (Object[] e : old.entries) if (!seenKeys.contains(keyText(e[0]))) dels.add(place(o, e[0]));
                }
                default -> {
                    for (Map.Entry<String, Object> f : now.fields.entrySet()) {
                        if (!old.fields.containsKey(f.getKey()) || !same(old.fields.get(f.getKey()), f.getValue())) sets.put(o + "." + f.getKey(), f.getValue());
                    }
                    for (String f : old.fields.keySet()) if (!now.fields.containsKey(f)) dels.add(o + "." + f);
                }
            }
        }

        /** Two written values alike: a number is not a truth value, and a whole number is one value with or without its point. */
        static boolean same(Object a, Object b) {
            if (a == null || b == null) return a == b;
            if ((a instanceof Boolean) != (b instanceof Boolean)) return false;
            if (a instanceof Number x && b instanceof Number y) {
                if (a instanceof Long && b instanceof Long) return a.equals(b);
                return x.doubleValue() == y.doubleValue();
            }
            if (a instanceof List<?> x && b instanceof List<?> y) {
                if (x.size() != y.size()) return false;
                for (int i = 0; i < x.size(); i++) if (!same(x.get(i), y.get(i))) return false;
                return true;
            }
            return a.equals(b);
        }

        // ------------------------------------------------------------------ the variables of a call

        void readLocals(Call call, StackFrame frame) throws Exception {
            LinkedHashMap<String, Value> out = new LinkedHashMap<>();
            if (call.self != null) out.put("this", call.self);
            List<LocalVariable> visible;
            try { visible = frame.visibleVariables(); } catch (AbsentInformationException e) { visible = List.of(); }
            int line = frame.location().lineNumber();
            List<LocalVariable> wanted = new ArrayList<>();
            for (LocalVariable v : visible) if (!v.name().contains("$")) wanted.add(v);
            // arguments first, in order, then the locals in the order the code declares them
            List<LocalVariable> args = new ArrayList<>();
            try { args = call.method.arguments(); } catch (AbsentInformationException ignored) {}
            List<String> argNames = new ArrayList<>();
            for (LocalVariable a : args) argNames.add(a.name());
            wanted.sort(Comparator.comparingLong(v -> v.isArgument() ? argNames.indexOf(v.name()) - 1_000_000L : declared(call, v.name(), line)));
            Map<LocalVariable, Value> values = wanted.isEmpty() ? Map.of() : frame.getValues(wanted);
            for (LocalVariable v : wanted) {
                Value value = values.get(v);
                if (safe(value)) out.put(v.name(), value);
            }
            // A variable the class file shows out of its range while the code still stands in its statement (a for-each's
            // variable at the loop's next look) keeps its value.
            for (Map.Entry<String, Value> had : call.locals.entrySet()) {
                if (out.containsKey(had.getKey()) || had.getKey().equals("this")) continue;
                for (RecorderCode.Decl d : call.info.decls) {
                    if (d.name().equals(had.getKey()) && d.line() <= line && line <= d.end()) { out.put(had.getKey(), had.getValue()); break; }
                }
            }
            call.locals = out;
        }

        long declared(Call call, String name, int line) {
            long best = Long.MAX_VALUE;
            for (RecorderCode.Decl d : call.info.decls) if (d.name().equals(name) && d.line() <= line && line <= d.end()) best = Math.min(best, d.pos());
            return best;
        }

        /** Whether a value is one the trace holds as a variable; an iterator, a lambda, a random number generator and the like are not. */
        boolean safe(Value v) {
            if (v == null || v instanceof PrimitiveValue) return true;
            try {
                return v instanceof ObjectReference o && kindOf(o) != null;
            } catch (Exception e) {
                return false;
            }
        }

        // ------------------------------------------------------------------ values

        String oid(ObjectReference o) {
            return ids.computeIfAbsent(o.uniqueID(), k -> "o" + nextId++);
        }

        static final Set<String> BOXES = Set.of("java.lang.Integer", "java.lang.Long", "java.lang.Short", "java.lang.Byte",
            "java.lang.Double", "java.lang.Float", "java.lang.Character", "java.lang.Boolean");
        static final Set<String> LISTS = Set.of("java.util.ArrayList", "java.util.LinkedList", "java.util.ArrayDeque", "java.util.Stack",
            "java.util.Vector", "java.util.PriorityQueue", "java.util.Arrays$ArrayList", "java.util.ImmutableCollections$ListN",
            "java.util.ImmutableCollections$List12", "java.util.ImmutableCollections$SubList", "java.util.ArrayList$SubList",
            "java.util.Collections$UnmodifiableList", "java.util.Collections$UnmodifiableRandomAccessList", "java.util.Collections$EmptyList",
            "java.util.Collections$SingletonList", "java.util.concurrent.CopyOnWriteArrayList", "java.util.Collections$SynchronizedRandomAccessList",
            "java.util.Collections$SynchronizedList", "java.util.Collections$UnmodifiableCollection");
        static final Set<String> SETS = Set.of("java.util.HashSet", "java.util.LinkedHashSet", "java.util.TreeSet",
            "java.util.ImmutableCollections$SetN", "java.util.ImmutableCollections$Set12", "java.util.Collections$UnmodifiableSet",
            "java.util.Collections$SetFromMap", "java.util.HashMap$KeySet", "java.util.LinkedHashMap$LinkedKeySet", "java.util.Collections$EmptySet",
            "java.util.Collections$SingletonSet", "java.util.TreeMap$KeySet");
        static final Set<String> MAPS = Set.of("java.util.HashMap", "java.util.LinkedHashMap", "java.util.TreeMap",
            "java.util.ImmutableCollections$MapN", "java.util.ImmutableCollections$Map1", "java.util.Collections$UnmodifiableMap",
            "java.util.Collections$EmptyMap", "java.util.Collections$SingletonMap");
        static final Set<String> ENTRIES = Set.of("java.util.HashMap$Node", "java.util.HashMap$TreeNode", "java.util.LinkedHashMap$Entry",
            "java.util.TreeMap$Entry", "java.util.AbstractMap$SimpleEntry", "java.util.AbstractMap$SimpleImmutableEntry", "java.util.KeyValueHolder");

        /** plain (a string or a boxed value), list, set, map, text (a StringBuilder), object, or null for a value the trace does not hold. */
        String kindOf(ObjectReference o) {
            ReferenceType t = o.referenceType();
            return kinds.computeIfAbsent(t, this::classify);
        }

        String classify(ReferenceType t) {
            String n = t.name();
            if (t instanceof ArrayType) return "list";
            if (n.equals("java.lang.String") || BOXES.contains(n)) return "plain";
            if (n.equals("java.lang.StringBuilder") || n.equals("java.lang.StringBuffer")) return "text";
            if (LISTS.contains(n) || ENTRIES.contains(n)) return "list";
            if (SETS.contains(n)) return "set";
            if (MAPS.contains(n)) return "map";
            if (n.contains("$$Lambda") || n.contains("$Lambda") || n.startsWith("java.") || n.startsWith("javax.") || n.startsWith("jdk.")
                    || n.startsWith("sun.") || n.startsWith("com.sun.") || n.startsWith("OpenGrindHarness")) return null;
            if (t instanceof ClassType c && c.classLoader() != null) {
                if (c.isEnum()) return null;
                return "object";
            }
            return null;
        }

        Object value(Value v, Map<Object, Object> found) {
            if (v == null) return null;
            if (v instanceof BooleanValue b) return b.value();
            if (v instanceof CharValue c) return String.valueOf(c.value());
            if (v instanceof LongValue || v instanceof IntegerValue || v instanceof ShortValue || v instanceof ByteValue) {
                return ((PrimitiveValue) v).longValue();
            }
            if (v instanceof DoubleValue || v instanceof FloatValue) return number(((PrimitiveValue) v).doubleValue());
            ObjectReference o = (ObjectReference) v;
            String k = kindOf(o);
            if (k == null) throw new Refusal("unsupported", "a value of type " + simple(o.referenceType().name()));
            if (k.equals("plain")) return plain(o);
            if (k.equals("text")) return text(o);
            String id = oid(o);
            found.putIfAbsent(id, o);
            return new RecorderJson.Ptr(id);
        }

        static Object number(double d) {
            if (Double.isNaN(d)) throw new Refusal("unsupported", "NaN");
            if (Double.isInfinite(d)) return new RecorderJson.Ptr(d > 0 ? "inf" : "-inf");
            return d;
        }

        Object plain(ObjectReference o) {
            Object had = immutable.get(o.uniqueID());
            if (had != null || immutable.containsKey(o.uniqueID())) return had;
            Object out;
            if (o instanceof StringReference s) out = s.value();
            else {
                Value v = o.getValue(o.referenceType().fieldByName("value"));
                out = value(v, new HashMap<>());
            }
            immutable.put(o.uniqueID(), out);
            return out;
        }

        /** A StringBuilder's text, from its bytes (LATIN1, or UTF-16 in this machine's order). */
        String text(ObjectReference o) {
            ReferenceType t = o.referenceType();
            Field fv = t.fieldByName("value"), fc = t.fieldByName("coder"), fn = t.fieldByName("count");
            if (fv == null || fc == null || fn == null) throw new Refusal("unsupported", "a value of type " + simple(t.name()));
            Map<Field, Value> vs = o.getValues(List.of(fv, fc, fn));
            int count = ((PrimitiveValue) vs.get(fn)).intValue();
            byte coder = ((PrimitiveValue) vs.get(fc)).byteValue();
            ArrayReference bytes = (ArrayReference) vs.get(fv);
            int n = coder == 0 ? count : count * 2;
            if (count > limits.get("items") * 64) throw new Refusal("too-big", "a text of more than " + limits.get("items") * 64 + " characters");
            List<Value> raw = n == 0 ? List.of() : bytes.getValues(0, n);
            StringBuilder out = new StringBuilder();
            for (int i = 0; i < count; i++) {
                if (coder == 0) out.append((char) (((ByteValue) raw.get(i)).value() & 0xff));
                else {
                    int lo = ((ByteValue) raw.get(2 * i)).value() & 0xff, hi = ((ByteValue) raw.get(2 * i + 1)).value() & 0xff;
                    out.append((char) (lo | (hi << 8)));
                }
            }
            return out.toString();
        }

        /** A key of a map or a member of a set: a plain value as itself, an object as its pointer. */
        Object key(Value v, Map<Object, Object> found) {
            return value(v, found);
        }

        Content content(String o, ObjectReference v, Map<Object, Object> found) {
            String k = kindOf(v);
            long most = limits.get("items");
            Content c = new Content(k.equals("object") ? "object" : k);
            switch (k) {
                case "list" -> {
                    List<Value> items = listItems(v);
                    work += 1 + items.size();
                    if (items.size() > most) throw new Refusal("too-big", "a list of more than " + most + " items");
                    c.items = new ArrayList<>();
                    for (Value x : items) c.items.add(value(x, found));
                }
                case "set" -> {
                    List<Value> members = setMembers(v);
                    work += 1 + members.size();
                    if (members.size() > most) throw new Refusal("too-big", "a set of more than " + most + " members");
                    LinkedHashMap<String, Object> had = order.computeIfAbsent(o, x -> new LinkedHashMap<>());
                    List<Object> now = new ArrayList<>();
                    for (Value m : members) now.add(key(m, found));
                    Set<String> texts = new HashSet<>();
                    for (Object m : now) texts.add(keyText(m));
                    had.keySet().removeIf(t -> !texts.contains(t));
                    now.sort(Recording::sortKey);
                    for (Object m : now) had.putIfAbsent(keyText(m), m);
                    c.items = new ArrayList<>(had.values());
                }
                case "map" -> {
                    List<Value[]> entries = mapEntries(v);
                    work += 1 + entries.size();
                    if (entries.size() > most) throw new Refusal("too-big", "a map of more than " + most + " entries");
                    c.entries = new ArrayList<>();
                    for (Value[] e : entries) c.entries.add(new Object[] {key(e[0], found), value(e[1], found)});
                }
                default -> {
                    work += 1;
                    ClassType t = (ClassType) v.referenceType();
                    List<Field> fields = new ArrayList<>();
                    for (Field f : t.allFields()) if (!f.isStatic() && !f.isSynthetic() && !f.name().startsWith("_")) fields.add(f);
                    Map<Field, Value> values = fields.isEmpty() ? Map.of() : v.getValues(fields);
                    c.type = simple(t.name());
                    if (c.type.length() > 40) c.type = c.type.substring(0, 40);
                    c.fields = new LinkedHashMap<>();
                    // fields in the order the class declares them, its superclass's first
                    List<Field> decl = new ArrayList<>();
                    for (ClassType x = t; x != null; x = x.superclass()) {
                        List<Field> own = new ArrayList<>();
                        for (Field f : x.fields()) if (fields.contains(f)) own.add(f);
                        decl.addAll(0, own);
                    }
                    for (Field f : decl) {
                        Value fv = values.get(f);
                        if (!safe(fv)) continue;
                        c.fields.put(f.name(), value(fv, found));
                    }
                    if (c.fields.size() > 32) throw new Refusal("too-big", "an object with more than 32 fields");
                }
            }
            if (work > limits.get("work")) throw new Refusal("too-slow", "the run is too much to write down");
            return c;
        }

        static String simple(String name) {
            return name.substring(Math.max(name.lastIndexOf('.'), name.lastIndexOf('$')) + 1);
        }

        Value field(ObjectReference o, String name) {
            Field f = o.referenceType().fieldByName(name);
            if (f == null) throw new Refusal("unsupported", "a value of type " + simple(o.referenceType().name()));
            return o.getValue(f);
        }

        Map<String, Value> fields(ObjectReference o, String... names) {
            ReferenceType t = o.referenceType();
            List<Field> fs = new ArrayList<>();
            for (String n : names) {
                Field f = t.fieldByName(n);
                if (f == null) throw new Refusal("unsupported", "a value of type " + simple(t.name()));
                fs.add(f);
            }
            Map<Field, Value> vs = o.getValues(fs);
            Map<String, Value> out = new HashMap<>();
            for (Field f : fs) out.put(f.name(), vs.get(f));
            return out;
        }

        static int intOf(Value v) { return ((PrimitiveValue) v).intValue(); }

        List<Value> array(Value a, int from, int to) {
            if (a == null || to <= from) return List.of();
            if (to - from > limits.get("items")) throw new Refusal("too-big", "a list of more than " + limits.get("items") + " items");
            return ((ArrayReference) a).getValues(from, to - from);
        }

        List<Value> listItems(ObjectReference v) {
            if (v instanceof ArrayReference a) {
                if (a.length() > limits.get("items")) throw new Refusal("too-big", "a list of more than " + limits.get("items") + " items");
                return a.length() == 0 ? List.of() : a.getValues();
            }
            String n = v.referenceType().name();
            switch (n) {
                case "java.util.ArrayList", "java.util.Arrays$ArrayList" -> {
                    if (n.endsWith("Arrays$ArrayList")) {
                        ArrayReference a = (ArrayReference) field(v, "a");
                        return listItems(a);
                    }
                    Map<String, Value> f = fields(v, "elementData", "size");
                    return array(f.get("elementData"), 0, intOf(f.get("size")));
                }
                case "java.util.Vector", "java.util.Stack" -> {
                    Map<String, Value> f = fields(v, "elementData", "elementCount");
                    return array(f.get("elementData"), 0, intOf(f.get("elementCount")));
                }
                case "java.util.PriorityQueue" -> {
                    Map<String, Value> f = fields(v, "queue", "size");
                    return array(f.get("queue"), 0, intOf(f.get("size")));
                }
                case "java.util.ArrayDeque" -> {
                    Map<String, Value> f = fields(v, "elements", "head", "tail");
                    ArrayReference a = (ArrayReference) f.get("elements");
                    int head = intOf(f.get("head")), tail = intOf(f.get("tail")), len = a.length();
                    if (head <= tail) return array(a, head, tail);
                    List<Value> out = new ArrayList<>(array(a, head, len));
                    out.addAll(array(a, 0, tail));
                    if (out.size() > limits.get("items")) throw new Refusal("too-big", "a list of more than " + limits.get("items") + " items");
                    return out;
                }
                case "java.util.LinkedList" -> {
                    List<Value> out = new ArrayList<>();
                    Value node = field(v, "first");
                    while (node instanceof ObjectReference x) {
                        if (out.size() >= limits.get("items")) throw new Refusal("too-big", "a list of more than " + limits.get("items") + " items");
                        Map<String, Value> f = fields(x, "item", "next");
                        out.add(f.get("item"));
                        node = f.get("next");
                    }
                    return out;
                }
                case "java.util.ImmutableCollections$ListN" -> {
                    Map<String, Value> f = fields(v, "elements");
                    ArrayReference a = (ArrayReference) f.get("elements");
                    return listItems(a);
                }
                case "java.util.ImmutableCollections$List12" -> {
                    Map<String, Value> f = fields(v, "e0", "e1");
                    List<Value> out = new ArrayList<>();
                    out.add(f.get("e0"));
                    Value e1 = f.get("e1");
                    if (e1 instanceof ObjectReference x && !x.referenceType().name().equals("java.lang.Object")) out.add(e1);
                    return out;
                }
                case "java.util.Collections$UnmodifiableList", "java.util.Collections$UnmodifiableRandomAccessList",
                     "java.util.Collections$SynchronizedList", "java.util.Collections$SynchronizedRandomAccessList" -> {
                    return listItems((ObjectReference) field(v, "list"));
                }
                case "java.util.Collections$UnmodifiableCollection" -> {
                    ObjectReference inner = (ObjectReference) field(v, "c");
                    String k = kindOf(inner);
                    if ("set".equals(k)) return setMembers(inner);
                    if ("list".equals(k)) return listItems(inner);
                    throw new Refusal("unsupported", "a value of type " + simple(n));
                }
                case "java.util.Collections$EmptyList" -> { return List.of(); }
                case "java.util.Collections$SingletonList" -> { return List.of(field(v, "element")); }
                case "java.util.concurrent.CopyOnWriteArrayList" -> { return listItems((ObjectReference) field(v, "array")); }
                case "java.util.ArrayList$SubList", "java.util.ImmutableCollections$SubList" -> {
                    Map<String, Value> f = fields(v, "root", "offset", "size");
                    List<Value> all = listItems((ObjectReference) f.get("root"));
                    int off = intOf(f.get("offset")), size = intOf(f.get("size"));
                    return all.subList(Math.min(off, all.size()), Math.min(off + size, all.size()));
                }
                default -> {
                    if (ENTRIES.contains(n)) {
                        Map<String, Value> f = fields(v, "key", "value");
                        return Arrays.asList(f.get("key"), f.get("value"));
                    }
                    throw new Refusal("unsupported", "a value of type " + simple(n));
                }
            }
        }

        List<Value> setMembers(ObjectReference v) {
            String n = v.referenceType().name();
            switch (n) {
                case "java.util.HashSet", "java.util.LinkedHashSet" -> { return keys(mapEntries((ObjectReference) field(v, "map"))); }
                case "java.util.TreeSet" -> { return keys(mapEntries((ObjectReference) field(v, "m"))); }
                case "java.util.Collections$UnmodifiableSet" -> { return setMembers((ObjectReference) field(v, "c")); }
                case "java.util.Collections$SetFromMap" -> { return keys(mapEntries((ObjectReference) field(v, "m"))); }
                case "java.util.HashMap$KeySet", "java.util.LinkedHashMap$LinkedKeySet" -> { return keys(mapEntries((ObjectReference) field(v, "this$0"))); }
                case "java.util.TreeMap$KeySet" -> { return keys(mapEntries((ObjectReference) field(v, "m"))); }
                case "java.util.Collections$EmptySet" -> { return List.of(); }
                case "java.util.Collections$SingletonSet" -> { return List.of(field(v, "element")); }
                case "java.util.ImmutableCollections$Set12" -> {
                    Map<String, Value> f = fields(v, "e0", "e1");
                    List<Value> out = new ArrayList<>();
                    out.add(f.get("e0"));
                    if (f.get("e1") instanceof ObjectReference x && !x.referenceType().name().equals("java.lang.Object")) out.add(f.get("e1"));
                    return out;
                }
                case "java.util.ImmutableCollections$SetN" -> {
                    List<Value> out = new ArrayList<>();
                    for (Value x : listItems((ObjectReference) field(v, "elements"))) if (x != null) out.add(x);
                    return out;
                }
                default -> throw new Refusal("unsupported", "a value of type " + simple(n));
            }
        }

        static List<Value> keys(List<Value[]> entries) {
            List<Value> out = new ArrayList<>();
            for (Value[] e : entries) out.add(e[0]);
            return out;
        }

        List<Value[]> mapEntries(ObjectReference v) {
            String n = v.referenceType().name();
            long most = limits.get("items");
            List<Value[]> out = new ArrayList<>();
            switch (n) {
                case "java.util.HashMap" -> {
                    Map<String, Value> f = fields(v, "table", "size");
                    if (intOf(f.get("size")) > most) throw new Refusal("too-big", "a map of more than " + most + " entries");
                    if (!(f.get("table") instanceof ArrayReference table) || intOf(f.get("size")) == 0) return out;
                    for (Value bucket : table.getValues()) {
                        Value node = bucket;
                        while (node instanceof ObjectReference x) {
                            Map<String, Value> e = fields(x, "key", "value", "next");
                            out.add(new Value[] {e.get("key"), e.get("value")});
                            node = e.get("next");
                        }
                    }
                }
                case "java.util.LinkedHashMap" -> {
                    Map<String, Value> f = fields(v, "head", "size");
                    if (intOf(f.get("size")) > most) throw new Refusal("too-big", "a map of more than " + most + " entries");
                    Value node = f.get("head");
                    while (node instanceof ObjectReference x) {
                        Map<String, Value> e = fields(x, "key", "value", "after");
                        out.add(new Value[] {e.get("key"), e.get("value")});
                        node = e.get("after");
                    }
                }
                case "java.util.TreeMap" -> {
                    Map<String, Value> f = fields(v, "root", "size");
                    if (intOf(f.get("size")) > most) throw new Refusal("too-big", "a map of more than " + most + " entries");
                    Deque<ObjectReference> path = new ArrayDeque<>();
                    Value node = f.get("root");
                    Map<Long, Map<String, Value>> read = new HashMap<>();
                    while (node instanceof ObjectReference || !path.isEmpty()) {
                        while (node instanceof ObjectReference x) {
                            Map<String, Value> e = fields(x, "key", "value", "left", "right");
                            read.put(x.uniqueID(), e);
                            path.push(x);
                            node = e.get("left");
                        }
                        ObjectReference x = path.pop();
                        Map<String, Value> e = read.get(x.uniqueID());
                        out.add(new Value[] {e.get("key"), e.get("value")});
                        node = e.get("right");
                    }
                }
                case "java.util.ImmutableCollections$MapN" -> {
                    List<Value> table = listItemsUnbounded((ArrayReference) field(v, "table"));
                    for (int i = 0; i + 1 < table.size(); i += 2) if (table.get(i) != null) out.add(new Value[] {table.get(i), table.get(i + 1)});
                }
                case "java.util.ImmutableCollections$Map1" -> {
                    Map<String, Value> f = fields(v, "k0", "v0");
                    out.add(new Value[] {f.get("k0"), f.get("v0")});
                }
                case "java.util.Collections$UnmodifiableMap" -> { return mapEntries((ObjectReference) field(v, "m")); }
                case "java.util.Collections$EmptyMap" -> { return out; }
                case "java.util.Collections$SingletonMap" -> {
                    Map<String, Value> f = fields(v, "k", "v");
                    out.add(new Value[] {f.get("k"), f.get("v")});
                }
                default -> throw new Refusal("unsupported", "a value of type " + simple(n));
            }
            if (out.size() > most) throw new Refusal("too-big", "a map of more than " + most + " entries");
            return out;
        }

        List<Value> listItemsUnbounded(ArrayReference a) {
            if (a.length() > 4 * limits.get("items") + 8) throw new Refusal("too-big", "a map of more than " + limits.get("items") + " entries");
            return a.length() == 0 ? List.of() : a.getValues();
        }

        /** A deterministic order for the members of a set that arrive on one line (recorder.py sort_key). */
        static int sortKey(Object a, Object b) {
            int ra = rank(a), rb = rank(b);
            if (ra != rb) return Integer.compare(ra, rb);
            if (a instanceof Boolean x) return Boolean.compare(x, (Boolean) b);
            if (a instanceof Number x) return Double.compare(x.doubleValue(), ((Number) b).doubleValue());
            if (a instanceof String x) return x.compareTo((String) b);
            return 0;
        }

        static int rank(Object v) {
            if (v == null) return 0;
            if (v instanceof Boolean) return 1;
            if (v instanceof Number) return 2;
            if (v instanceof String) return 3;
            return 5;
        }

        // ------------------------------------------------------------------ a call's words

        Map<String, Object> enterOf(Call call) throws Exception {
            List<Object> args = new ArrayList<>();
            List<String> shown = new ArrayList<>();
            List<String> params = new ArrayList<>();
            try { for (LocalVariable a : call.method.arguments()) params.add(a.name()); } catch (AbsentInformationException ignored) {}
            if (call.self != null && call.seen.containsKey("this")) args.add(Arrays.asList("this", call.seen.get("this")));
            for (String p : params) {
                if (!call.seen.containsKey(p)) continue;
                args.add(Arrays.asList(p, call.seen.get(p)));
                shown.add(words(call.seen.get(p), 0));
            }
            String fn = fnName(call.method);
            String text = fn + "(" + String.join(", ", shown) + ")";
            if (text.length() > 120) text = text.substring(0, 119) + "…";
            Map<String, Object> enter = new LinkedHashMap<>();
            enter.put("fn", fn);
            enter.put("text", text);
            if (args.size() > 16) args = args.subList(0, 16);
            enter.put("args", args);
            return enter;
        }

        static String words(double seconds) {
            return seconds == Math.rint(seconds) ? String.valueOf((long) seconds) : String.valueOf(seconds);
        }

        /** formats/figure.json steps.words, of a written value. */
        String words(Object v, int depth) {
            if (v == null) return "null";
            if (v instanceof Boolean b) return b ? "true" : "false";
            if (v instanceof Number) return RecorderJson.numberWords(v);
            if (v instanceof String s) {
                StringBuilder out = new StringBuilder();
                RecorderJson.string(out, s);
                return unescape(out.toString());
            }
            RecorderJson.Ptr p = (RecorderJson.Ptr) v;
            if (p.id().equals("inf")) return "∞";
            if (p.id().equals("-inf")) return "-∞";
            if (depth > 5) return "…";
            Content c = heap.get(p.id());
            if (c == null) return "…";
            switch (c.kind) {
                case "list", "set" -> {
                    List<Object> items = new ArrayList<>(c.items);
                    if (c.kind.equals("set")) items.sort(Recording::sortKey);
                    List<String> ws = new ArrayList<>();
                    for (Object x : items.subList(0, Math.min(64, items.size()))) ws.add(words(x, depth + 1));
                    return "[" + String.join(", ", ws) + "]";
                }
                case "map" -> {
                    List<String> ws = new ArrayList<>();
                    for (Object[] e : c.entries.subList(0, Math.min(64, c.entries.size()))) ws.add(words(e[0], depth + 1) + ": " + words(e[1], depth + 1));
                    return "{" + String.join(", ", ws) + "}";
                }
                default -> {
                    return c.fields.containsKey("val") ? words(c.fields.get("val"), depth + 1) : c.type;
                }
            }
        }

        /** Python's json.dumps(ensure_ascii=False): only quotes, backslashes and control characters escaped. */
        static String unescape(String json) {
            StringBuilder out = new StringBuilder();
            for (int i = 0; i < json.length(); i++) {
                char c = json.charAt(i);
                if (c == '\\' && json.charAt(i + 1) == 'u') {
                    int code = Integer.parseInt(json.substring(i + 2, i + 6), 16);
                    if (code >= 0x20 && code != 0x7f) { out.append((char) code); i += 5; continue; }
                }
                out.append(c);
            }
            return out.toString();
        }

        // ------------------------------------------------------------------ what a line's syntax says

        /** The places the line stores and reads, worked out from what is written as the line starts. */
        void atLine(Call call, int line, List<Object[]> stores, List<String> reads) {
            for (RecorderCode.Store s : call.info.stores.getOrDefault(line, List.of())) {
                try {
                    if (s.name() != null) stores.add(new Object[] {"name", s.name(), s.loop()});
                    else if (s.target() instanceof com.sun.source.tree.IdentifierTree id && call.seen.containsKey(id.getName().toString())) {
                        stores.add(new Object[] {"name", id.getName().toString(), s.loop()});
                    } else stores.add(new Object[] {"place", placeOf(call, s.target(), true), s.loop()});
                } catch (Unsafe | RuntimeException ignored) {
                }
            }
            Set<String> seen = new LinkedHashSet<>();
            for (com.sun.source.tree.ExpressionTree node : call.info.reads.getOrDefault(line, List.of())) {
                String text;
                try {
                    if (node instanceof com.sun.source.tree.IdentifierTree id && call.seen.containsKey(id.getName().toString())) {
                        text = id.getName().toString();
                    } else {
                        text = placeOf(call, node, false);
                    }
                } catch (Unsafe | RuntimeException e) {
                    continue;
                }
                seen.add(text);
            }
            for (String t : seen) {
                if (reads.size() >= 16) break;
                reads.add(t);
            }
        }

        /** The place an expression stands for, as the trace writes it: o3[2], o3["k"], o1.next. */
        String placeOf(Call call, com.sun.source.tree.ExpressionTree node, boolean storing) throws Unsafe {
            node = RecorderCode.strip(node);
            if (node instanceof com.sun.source.tree.IdentifierTree id) {
                String name = id.getName().toString();
                if (call.seen.containsKey(name)) return name;
                Object self = call.seen.get("this");
                if (self instanceof RecorderJson.Ptr p && heap.get(p.id()) != null && heap.get(p.id()).fields.containsKey(name)) return p.id() + "." + name;
                throw UNSAFE;
            }
            if (node instanceof com.sun.source.tree.ArrayAccessTree a) return at(evaluate(call, a.getExpression()), evaluate(call, a.getIndex()));
            if (node instanceof com.sun.source.tree.MemberSelectTree m) {
                Object base = evaluate(call, m.getExpression());
                if (base instanceof RecorderJson.Ptr p && heap.get(p.id()) != null && heap.get(p.id()).kind.equals("object")
                        && heap.get(p.id()).fields.containsKey(m.getIdentifier().toString())) {
                    return p.id() + "." + m.getIdentifier();
                }
                throw UNSAFE;
            }
            if (node instanceof com.sun.source.tree.MethodInvocationTree c && c.getMethodSelect() instanceof com.sun.source.tree.MemberSelectTree m) {
                String what = m.getIdentifier().toString();
                if (RecorderCode.isSize(c)) {
                    com.sun.source.tree.ExpressionTree r = RecorderCode.strip(m.getExpression());
                    return placeOf(call, r, false);
                }
                if (what.equals("get") || what.equals("set") || what.equals("put")) return at(evaluate(call, m.getExpression()), evaluate(call, c.getArguments().get(0)));
            }
            throw UNSAFE;
        }

        String at(Object base, Object index) throws Unsafe {
            if (!(base instanceof RecorderJson.Ptr p)) throw UNSAFE;
            Content c = heap.get(p.id());
            if (c == null) throw UNSAFE;
            if (c.kind.equals("list")) {
                if (!(index instanceof Long i) || i < 0 || i >= c.items.size()) throw UNSAFE;
                return p.id() + "[" + i + "]";
            }
            if (c.kind.equals("map")) {
                if (index instanceof RecorderJson.Ptr q && !ids.containsValue(q.id())) throw UNSAFE;
                return place(p.id(), index);
            }
            throw UNSAFE;
        }

        Object evaluate(Call call, com.sun.source.tree.ExpressionTree node) throws Unsafe {
            node = RecorderCode.strip(node);
            switch (node) {
                case com.sun.source.tree.LiteralTree l -> {
                    Object v = l.getValue();
                    if (v == null || v instanceof Boolean || v instanceof String) return v;
                    if (v instanceof Character ch) return String.valueOf(ch);
                    if (v instanceof Integer || v instanceof Long) return ((Number) v).longValue();
                    if (v instanceof Number n) return n.doubleValue();
                    throw UNSAFE;
                }
                case com.sun.source.tree.IdentifierTree id -> {
                    String name = id.getName().toString();
                    if (call.seen.containsKey(name)) return call.seen.get(name);
                    Object self = call.seen.get("this");
                    if (self instanceof RecorderJson.Ptr p && heap.get(p.id()) != null && heap.get(p.id()).fields.containsKey(name)) return heap.get(p.id()).fields.get(name);
                    throw UNSAFE;
                }
                case com.sun.source.tree.UnaryTree u when u.getKind() == com.sun.source.tree.Tree.Kind.UNARY_MINUS
                        || u.getKind() == com.sun.source.tree.Tree.Kind.UNARY_PLUS -> {
                    Object v = evaluate(call, u.getExpression());
                    if (!(v instanceof Number n)) throw UNSAFE;
                    if (u.getKind() == com.sun.source.tree.Tree.Kind.UNARY_PLUS) return v;
                    return v instanceof Long x ? (Object) (-x) : (Object) (-n.doubleValue());
                }
                case com.sun.source.tree.BinaryTree b when b.getKind() == com.sun.source.tree.Tree.Kind.PLUS
                        || b.getKind() == com.sun.source.tree.Tree.Kind.MINUS -> {
                    Object x = evaluate(call, b.getLeftOperand()), y = evaluate(call, b.getRightOperand());
                    if (!(x instanceof Number m) || !(y instanceof Number n)) throw UNSAFE;
                    boolean plus = b.getKind() == com.sun.source.tree.Tree.Kind.PLUS;
                    if (x instanceof Long p && y instanceof Long q) return plus ? p + q : p - q;
                    return plus ? m.doubleValue() + n.doubleValue() : m.doubleValue() - n.doubleValue();
                }
                case com.sun.source.tree.MemberSelectTree m -> {
                    Object base = evaluate(call, m.getExpression());
                    if (!(base instanceof RecorderJson.Ptr p) || heap.get(p.id()) == null) throw UNSAFE;
                    Content c = heap.get(p.id());
                    String f = m.getIdentifier().toString();
                    if (c.kind.equals("list") && f.equals("length")) return (long) c.items.size();
                    if (c.kind.equals("object") && c.fields.containsKey(f)) return c.fields.get(f);
                    throw UNSAFE;
                }
                case com.sun.source.tree.ArrayAccessTree a -> {
                    Object base = evaluate(call, a.getExpression()), i = evaluate(call, a.getIndex());
                    if (!(base instanceof RecorderJson.Ptr p) || heap.get(p.id()) == null || !heap.get(p.id()).kind.equals("list")) throw UNSAFE;
                    List<Object> items = heap.get(p.id()).items;
                    if (!(i instanceof Long k) || k < 0 || k >= items.size()) throw UNSAFE;
                    return items.get((int) (long) k);
                }
                case com.sun.source.tree.MethodInvocationTree c when RecorderCode.isGet(c) -> {
                    com.sun.source.tree.MemberSelectTree m = (com.sun.source.tree.MemberSelectTree) c.getMethodSelect();
                    Object base = evaluate(call, m.getExpression()), i = evaluate(call, c.getArguments().get(0));
                    if (!(base instanceof RecorderJson.Ptr p) || heap.get(p.id()) == null) throw UNSAFE;
                    Content content = heap.get(p.id());
                    if (content.kind.equals("list") && i instanceof Long k && k >= 0 && k < content.items.size()) return content.items.get((int) (long) k);
                    if (content.kind.equals("map")) {
                        String t = keyText(i);
                        for (Object[] e : content.entries) if (keyText(e[0]).equals(t)) return e[1];
                    }
                    throw UNSAFE;
                }
                default -> throw UNSAFE;
            }
        }

        void sameValueWrites(Pending p, Snapshot s, Map<String, Object> sets, boolean loopsOk) {
            for (Object[] store : p.stores) {
                if ((Boolean) store[2] && !loopsOk) continue;
                String what = (String) store[1];
                if (store[0].equals("name")) {
                    for (Object[] n : s.names) {
                        @SuppressWarnings("unchecked")
                        Map<String, Object> now = (Map<String, Object>) n[1];
                        if (n[0] == p.call && now.containsKey(what)) sets.putIfAbsent(what, now.get(what));
                    }
                    continue;
                }
                Object v = valueAt(what, s.heap);
                if (v != MISSING) sets.putIfAbsent(what, v);
            }
        }

        static final Object MISSING = new Object();

        Object valueAt(String place, Map<String, Content> now) {
            int dot = place.indexOf('.'), br = place.indexOf('[');
            if (br > 0 && (dot < 0 || br < dot)) {
                Content c = now.get(place.substring(0, br));
                String key = place.substring(br + 1, place.length() - 1);
                if (c == null) return MISSING;
                if (c.kind.equals("list")) {
                    int i = Integer.parseInt(key);
                    return i < c.items.size() ? c.items.get(i) : MISSING;
                }
                if (c.kind.equals("map")) for (Object[] e : c.entries) if (keyText(e[0]).equals(key)) return e[1];
                return MISSING;
            }
            if (dot > 0) {
                Content c = now.get(place.substring(0, dot));
                String f = place.substring(dot + 1);
                return c != null && c.kind.equals("object") && c.fields.containsKey(f) ? c.fields.get(f) : MISSING;
            }
            return MISSING;
        }

        // ------------------------------------------------------------------ the answer

        Map<String, Object> answer() throws Exception {
            Object actual = null;
            if (stopped == null) {
                Map<String, Object> result = null;
                try { run.process.waitFor(3, java.util.concurrent.TimeUnit.SECONDS); } catch (InterruptedException ignored) {}
                Path path = run.dir.resolve("results.jsonl");
                if (Files.exists(path)) {
                    for (String l : Files.readAllLines(path, StandardCharsets.UTF_8)) {
                        if (l.isBlank()) continue;
                        @SuppressWarnings("unchecked")
                        Map<String, Object> r = (Map<String, Object>) RecorderJson.parse(l);
                        if ("case".equals(r.get("event")) || "fatal".equals(r.get("event"))) result = r;
                    }
                }
                if (result == null) throw new Refusal("error", "the run gave no answer");
                if ("fatal".equals(result.get("event"))) throw new Refusal("error", String.valueOf(result.get("message")));
                if (!Boolean.TRUE.equals(result.get("ok"))) throw new Refusal("error", String.valueOf(result.get("error")));
                actual = result.get("actual");
            }
            for (Map<String, Object> f : frames) if (f != stopped) f.remove("error");
            if (frames.isEmpty() || !frames.get(0).containsKey("enter")) {
                throw new Refusal("error", run.design ? run.entry + " ran no line of its own" : "the function ran no line of its own");
            }
            Map<String, Object> trace = new LinkedHashMap<>();
            trace.put("format", 1L);
            trace.put("solution", run.record.getOrDefault("solution", "yours"));
            trace.put("test", run.record.getOrDefault("test", "given"));
            trace.put("language", "java");
            String runtime = "java " + vmVersion();
            trace.put("runtime", runtime.length() > 40 ? runtime.substring(0, 40) : runtime);
            trace.put("entry", run.entry);
            List<Object> out = new ArrayList<>();
            for (Map<String, Object> f : frames) {
                Map<String, Object> o = new LinkedHashMap<>();
                for (String k : KEY_ORDER) if (f.containsKey(k)) o.put(k, f.get(k));
                out.add(o);
            }
            trace.put("frames", out);
            Map<String, Object> roles = new LinkedHashMap<>();
            for (String name : entered) {
                for (RecorderCode.MethodCode m : code.methods) {
                    if (m.name.equals(name) && !m.roles.isEmpty() && !roles.containsKey(name)) roles.put(name, m.roles);
                }
                if (roles.size() >= 16) break;
            }
            if (!roles.isEmpty()) trace.put("roles", roles);
            if (stopped == null) trace.put("result", actual);
            Map<String, Object> answer = new LinkedHashMap<>();
            answer.put("trace", trace);
            answer.put("actual", stopped == null ? actual : null);
            return answer;
        }

        String vmVersion() {
            try { return vm.version(); } catch (Exception e) { return ""; }
        }
    }
}
