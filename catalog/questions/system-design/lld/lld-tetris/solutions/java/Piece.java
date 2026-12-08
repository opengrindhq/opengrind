import java.util.ArrayList;
import java.util.List;

/**
 * The falling piece: a shape, which of its turns it shows, and where its box's top left corner is.
 * Moving or turning makes a new piece, so a move can be tried before it is kept.
 */
record Piece(Shape shape, int turn, int row, int col) {
    List<int[]> cells() {
        List<int[]> out = new ArrayList<>();
        for (int[] cell : shape.cells(turn)) {
            out.add(new int[] {row + cell[0], col + cell[1]});
        }
        return out;
    }

    Piece moved(int dr, int dc) {
        return new Piece(shape, turn, row + dr, col + dc);
    }

    Piece turned() {
        return new Piece(shape, (turn + 1) % 4, row, col);
    }
}
