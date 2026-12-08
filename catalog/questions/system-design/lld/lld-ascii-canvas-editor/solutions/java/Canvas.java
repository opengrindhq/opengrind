import java.util.ArrayList;
import java.util.Arrays;
import java.util.List;
import java.util.Map;
import java.util.TreeMap;

/** The drawing: shapes by id, drawn lowest id first, on a grid of a fixed size. */
class Canvas {
    final int width;
    final int height;
    private final TreeMap<Integer, Shape> shapes = new TreeMap<>();
    private int lastId = 0;

    Canvas(int width, int height) {
        this.width = width;
        this.height = height;
    }

    int newId() {
        lastId++;
        return lastId;
    }

    void put(int shapeId, Shape shape) {
        shapes.put(shapeId, shape);
    }

    Shape take(int shapeId) {
        return shapes.remove(shapeId);
    }

    Shape get(int shapeId) {
        return shapes.get(shapeId);
    }

    int hit(int x, int y) {
        if (x < 0 || x >= width || y < 0 || y >= height) {
            return 0;
        }
        for (Map.Entry<Integer, Shape> entry : shapes.descendingMap().entrySet()) {
            if (entry.getValue().covers(x, y)) {
                return entry.getKey();
            }
        }
        return 0;
    }

    List<String> render() {
        List<String> rows = new ArrayList<>();
        if (width < 1 || height < 1) {
            return rows;
        }
        char[][] grid = new char[height][width];
        for (char[] row : grid) {
            Arrays.fill(row, ' ');
        }
        for (Shape shape : shapes.values()) {
            for (Cell cell : shape.cells()) {
                if (cell.x >= 0 && cell.x < width && cell.y >= 0 && cell.y < height) {
                    grid[cell.y][cell.x] = cell.ch;
                }
            }
        }
        for (char[] row : grid) {
            rows.add(new String(row));
        }
        return rows;
    }
}
