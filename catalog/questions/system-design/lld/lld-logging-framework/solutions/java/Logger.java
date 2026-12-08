import java.util.ArrayList;
import java.util.List;

/** One named logger: its own level if set, its parent, and the destinations attached to it. */
class Logger {
    final String name;
    final Logger parent;
    Integer level = null;
    final List<Destination> attached = new ArrayList<>();

    Logger(String name, Logger parent) {
        this.name = name;
        this.parent = parent;
    }

    int effectiveLevel() {
        Logger logger = this;
        while (logger.level == null) {
            logger = logger.parent;
        }
        return logger.level;
    }

    List<Destination> route() {
        List<Destination> found = new ArrayList<>();
        for (Logger logger = this; logger != null; logger = logger.parent) {
            for (Destination destination : logger.attached) {
                if (!found.contains(destination)) found.add(destination);
            }
        }
        return found;
    }
}
