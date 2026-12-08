import java.util.ArrayList;
import java.util.HashMap;
import java.util.HashSet;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;
import java.util.Set;

/** One player's grid: their ships, and the cells fired at. */
class Board {
    final int size;
    /** Name to ship, in the order placed. */
    private final Map<String, Ship> ships = new LinkedHashMap<>();
    private final Map<Cell, Ship> occupied = new HashMap<>();
    private final Set<Cell> shots = new HashSet<>();

    Board(int size) {
        this.size = size;
    }

    boolean inGrid(Cell cell) {
        return cell.row >= 0 && cell.row < size && cell.col >= 0 && cell.col < size;
    }

    boolean place(Ship ship) {
        if (ship.name.isEmpty() || ships.containsKey(ship.name) || ship.cells.isEmpty()) {
            return false;
        }
        if (new HashSet<>(ship.cells).size() != ship.cells.size()) {
            return false;
        }
        for (Cell cell : ship.cells) {
            if (!inGrid(cell) || occupied.containsKey(cell)) {
                return false;
            }
        }
        ships.put(ship.name, ship);
        for (Cell cell : ship.cells) {
            occupied.put(cell, ship);
        }
        return true;
    }

    int shipCount() {
        return ships.size();
    }

    /** miss, hit or sunk; null when the cell is off the grid or was fired at before. */
    String receive(Cell cell) {
        if (!inGrid(cell) || shots.contains(cell)) {
            return null;
        }
        shots.add(cell);
        Ship ship = occupied.get(cell);
        if (ship == null) {
            return "miss";
        }
        ship.hit(cell);
        return ship.isSunk() ? "sunk" : "hit";
    }

    int remaining() {
        int afloat = 0;
        for (Ship ship : ships.values()) {
            if (!ship.isSunk()) {
                afloat++;
            }
        }
        return afloat;
    }

    List<String> render(boolean own) {
        List<String> rows = new ArrayList<>();
        for (int r = 0; r < size; r++) {
            StringBuilder row = new StringBuilder();
            for (int c = 0; c < size; c++) {
                row.append(symbol(new Cell(r, c), own));
            }
            rows.add(row.toString());
        }
        return rows;
    }

    private char symbol(Cell cell, boolean own) {
        Ship ship = occupied.get(cell);
        boolean fired = shots.contains(cell);
        if (own) {
            if (ship != null) {
                return fired ? 'x' : 'S';
            }
            return fired ? 'o' : '.';
        }
        if (!fired) {
            return '.';
        }
        if (ship == null) {
            return 'o';
        }
        return ship.isSunk() ? '#' : 'x';
    }
}
