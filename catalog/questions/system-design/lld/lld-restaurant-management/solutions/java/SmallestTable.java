import java.util.List;

/** Takes the table with the fewest seats that is big enough; the first one listed wins a tie. */
class SmallestTable implements TablePicker {
    @Override
    public Table pick(List<Table> candidates, int size) {
        Table best = null;
        for (Table table : candidates) {
            if (table.seats >= size && (best == null || table.seats < best.seats)) {
                best = table;
            }
        }
        return best;
    }
}
