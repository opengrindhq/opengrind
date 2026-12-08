import java.util.List;

/** The four levels, lowest first, compared by their place in the list. */
class Level {
    static final List<String> NAMES = List.of("debug", "info", "warning", "error");

    static int rank(String name) {
        return NAMES.indexOf(name);
    }
}
