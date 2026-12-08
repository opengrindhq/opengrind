import java.util.List;

interface Store {
    /** Adds one complete change at the end. */
    void append(Change change);

    /** Adds half a record, as if the process died while writing it. */
    void appendTorn();

    /** Every complete change in order. A half-written tail is dropped. */
    List<Change> load();

    /** Swaps in a whole new set of changes in one step. */
    void replace(List<Change> changes);

    /** How many complete changes there are. */
    int length();
}
