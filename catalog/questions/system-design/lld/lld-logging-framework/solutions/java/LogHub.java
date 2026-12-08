import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

/** Owns every logger and destination, and turns one call into lines in the right places. */
class LogHub {
    private final Logger root = new Logger("root", null);
    private final Map<String, Logger> loggers = new HashMap<>();
    private final Map<String, Destination> destinations = new HashMap<>();
    private final Map<String, MemorySink> sinks = new HashMap<>();

    LogHub() {
        root.level = Level.rank("info");
        loggers.put("root", root);
    }

    Logger logger(String name) {
        Logger known = loggers.get(name);
        if (known != null) return known;
        if (name.isEmpty() || name.startsWith(".") || name.endsWith(".") || name.contains("..")) return null;
        int dot = name.lastIndexOf('.');
        Logger parent = dot < 0 ? root : logger(name.substring(0, dot));
        Logger made = new Logger(name, parent);
        loggers.put(name, made);
        return made;
    }

    private Destination create(String name) {
        MemorySink sink = new MemorySink();
        sinks.put(name, sink);
        Destination destination = new Destination(name, sink);
        destinations.put(name, destination);
        return destination;
    }

    boolean addDestination(String name) {
        if (name.isEmpty() || destinations.containsKey(name)) return false;
        root.attached.add(create(name));
        return true;
    }

    boolean setLevel(String loggerName, String level) {
        int rank = Level.rank(level);
        Logger logger = logger(loggerName);
        if (rank < 0 || logger == null) return false;
        logger.level = rank;
        return true;
    }

    boolean attach(String loggerName, String destinationName) {
        Logger logger = logger(loggerName);
        if (logger == null || destinationName.isEmpty()) return false;
        Destination destination = destinations.get(destinationName);
        if (destination == null) destination = create(destinationName);
        if (logger.attached.contains(destination)) return false;
        logger.attached.add(destination);
        return true;
    }

    int log(String loggerName, String level, String message, long at) {
        int rank = Level.rank(level);
        Logger logger = logger(loggerName);
        if (rank < 0 || logger == null || rank < logger.effectiveLevel()) return 0;
        LogEvent event = new LogEvent(at, level, logger.name, message);
        int written = 0;
        for (Destination destination : logger.route()) {
            if (destination.accept(event)) written++;
        }
        return written;
    }

    List<String> lines(String name) {
        MemorySink sink = sinks.get(name);
        return sink == null ? new ArrayList<>() : new ArrayList<>(sink.lines);
    }

    boolean setFormat(String name, String pattern) {
        Destination destination = destinations.get(name);
        if (destination == null) return false;
        destination.setFormat(pattern);
        return true;
    }

    boolean setThreshold(String name, String level) {
        Destination destination = destinations.get(name);
        int rank = Level.rank(level);
        if (destination == null || rank < 0) return false;
        destination.setThreshold(rank);
        return true;
    }

    boolean setBuffer(String name, int size) {
        Destination destination = destinations.get(name);
        if (destination == null || size < 0) return false;
        destination.setBuffer(size);
        return true;
    }

    int flush(String name) {
        Destination destination = destinations.get(name);
        return destination == null ? 0 : destination.flush();
    }
}
