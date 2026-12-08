import java.util.List;

/** The class the tests call. It only passes calls along to the hub. */
class LoggingFramework {
    private final LogHub hub = new LogHub();

    public LoggingFramework() {
    }

    public boolean addDestination(String name) {
        return hub.addDestination(name);
    }

    public boolean setLevel(String level) {
        return hub.setLevel("root", level);
    }

    public int log(String level, String message, long at) {
        return hub.log("root", level, message, at);
    }

    public List<String> lines(String destination) {
        return hub.lines(destination);
    }

    public boolean setLoggerLevel(String logger, String level) {
        return hub.setLevel(logger, level);
    }

    public boolean attach(String logger, String destination) {
        return hub.attach(logger, destination);
    }

    public int logAs(String logger, String level, String message, long at) {
        return hub.log(logger, level, message, at);
    }

    public boolean setFormat(String destination, String pattern) {
        return hub.setFormat(destination, pattern);
    }

    public boolean setThreshold(String destination, String level) {
        return hub.setThreshold(destination, level);
    }

    public boolean setBuffer(String destination, int size) {
        return hub.setBuffer(destination, size);
    }

    public int flush(String destination) {
        return hub.flush(destination);
    }
}
