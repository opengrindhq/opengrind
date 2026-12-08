import java.util.List;

interface TablePicker {
    /** The table to use from these candidates, or null if none will do. */
    Table pick(List<Table> candidates, int size);
}
