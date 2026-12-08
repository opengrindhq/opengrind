import java.util.ArrayList;
import java.util.List;

/**
 * One of the seven pieces: its letter, the size of the square box it turns in, and its cells in each of the
 * four turns, as {row, column} inside the box. A turn is a quarter turn clockwise.
 */
class Shape {
    private final char letter;
    private final int size;
    private final List<List<int[]>> turns = new ArrayList<>();

    Shape(char letter, int size, int[][] cells) {
        this.letter = letter;
        this.size = size;
        List<int[]> turn = List.of(cells);
        for (int t = 0; t < 4; t++) {
            turns.add(turn);
            List<int[]> next = new ArrayList<>();
            for (int[] cell : turn) {
                next.add(new int[] {cell[1], size - 1 - cell[0]});
            }
            turn = next;
        }
    }

    static Shape of(char letter) {
        return switch (letter) {
            case 'I' -> new Shape('I', 4, new int[][] {{1, 0}, {1, 1}, {1, 2}, {1, 3}});
            case 'O' -> new Shape('O', 2, new int[][] {{0, 0}, {0, 1}, {1, 0}, {1, 1}});
            case 'T' -> new Shape('T', 3, new int[][] {{0, 1}, {1, 0}, {1, 1}, {1, 2}});
            case 'S' -> new Shape('S', 3, new int[][] {{0, 1}, {0, 2}, {1, 0}, {1, 1}});
            case 'Z' -> new Shape('Z', 3, new int[][] {{0, 0}, {0, 1}, {1, 1}, {1, 2}});
            case 'J' -> new Shape('J', 3, new int[][] {{0, 0}, {1, 0}, {1, 1}, {1, 2}});
            default -> new Shape('L', 3, new int[][] {{0, 2}, {1, 0}, {1, 1}, {1, 2}});
        };
    }

    char letter() {
        return letter;
    }

    int size() {
        return size;
    }

    List<int[]> cells(int turn) {
        return turns.get(turn);
    }
}
