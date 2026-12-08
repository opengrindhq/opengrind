import java.util.ArrayList;
import java.util.List;

/** A hollow rectangle: + at the corners, - along the top and bottom, | down the sides. */
class Box implements Shape {
    final int x;
    final int y;
    final int w;
    final int h;

    Box(int x, int y, int w, int h) {
        this.x = x;
        this.y = y;
        this.w = w;
        this.h = h;
    }

    static Box of(int x, int y, int w, int h) {
        return w >= 2 && h >= 2 ? new Box(x, y, w, h) : null;
    }

    private boolean onBorder(int col, int row) {
        return col == x || col == x + w - 1 || row == y || row == y + h - 1;
    }

    @Override
    public List<Cell> cells() {
        List<Cell> out = new ArrayList<>();
        for (int row = y; row < y + h; row++) {
            for (int col = x; col < x + w; col++) {
                if (!onBorder(col, row)) {
                    continue;
                }
                boolean side = col == x || col == x + w - 1;
                boolean end = row == y || row == y + h - 1;
                out.add(new Cell(col, row, side && end ? '+' : end ? '-' : '|'));
            }
        }
        return out;
    }

    @Override
    public boolean covers(int px, int py) {
        boolean inside = px >= x && px < x + w && py >= y && py < y + h;
        return inside && onBorder(px, py);
    }

    @Override
    public Shape moved(int dx, int dy) {
        return new Box(x + dx, y + dy, w, h);
    }
}
