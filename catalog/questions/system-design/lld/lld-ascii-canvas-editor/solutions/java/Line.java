import java.util.ArrayList;
import java.util.List;

/** A horizontal line of - or a vertical line of |, both ends included. */
class Line implements Shape {
    final int x1;
    final int y1;
    final int x2;
    final int y2;

    Line(int x1, int y1, int x2, int y2) {
        this.x1 = x1;
        this.y1 = y1;
        this.x2 = x2;
        this.y2 = y2;
    }

    static Line of(int x1, int y1, int x2, int y2) {
        return y1 == y2 || x1 == x2 ? new Line(x1, y1, x2, y2) : null;
    }

    private boolean horizontal() {
        return y1 == y2;
    }

    @Override
    public List<Cell> cells() {
        List<Cell> out = new ArrayList<>();
        if (horizontal()) {
            for (int col = Math.min(x1, x2); col <= Math.max(x1, x2); col++) {
                out.add(new Cell(col, y1, '-'));
            }
        } else {
            for (int row = Math.min(y1, y2); row <= Math.max(y1, y2); row++) {
                out.add(new Cell(x1, row, '|'));
            }
        }
        return out;
    }

    @Override
    public boolean covers(int x, int y) {
        if (horizontal()) {
            return y == y1 && x >= Math.min(x1, x2) && x <= Math.max(x1, x2);
        }
        return x == x1 && y >= Math.min(y1, y2) && y <= Math.max(y1, y2);
    }

    @Override
    public Shape moved(int dx, int dy) {
        return new Line(x1 + dx, y1 + dy, x2 + dx, y2 + dy);
    }
}
