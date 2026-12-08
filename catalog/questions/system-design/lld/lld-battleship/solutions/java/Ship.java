import java.util.ArrayList;
import java.util.HashSet;
import java.util.List;
import java.util.Set;

/** A named set of cells, and which of them have been hit. */
class Ship {
    final String name;
    final List<Cell> cells;
    final Set<Cell> hits = new HashSet<>();

    Ship(String name, List<Cell> cells) {
        this.name = name;
        this.cells = cells;
    }

    static Ship line(String name, int length, int row, int col, boolean horizontal) {
        List<Cell> cells = new ArrayList<>();
        for (int i = 0; i < length; i++) {
            cells.add(horizontal ? new Cell(row, col + i) : new Cell(row + i, col));
        }
        return new Ship(name, cells);
    }

    /** A ship from row and column pairs, or null when a pair is not two numbers. */
    static Ship ofPairs(String name, List<List<Integer>> pairs) {
        List<Cell> cells = new ArrayList<>();
        for (List<Integer> pair : pairs) {
            if (pair.size() != 2) {
                return null;
            }
            cells.add(new Cell(pair.get(0), pair.get(1)));
        }
        return new Ship(name, cells);
    }

    void hit(Cell cell) {
        hits.add(cell);
    }

    boolean isSunk() {
        return hits.size() == cells.size();
    }
}
