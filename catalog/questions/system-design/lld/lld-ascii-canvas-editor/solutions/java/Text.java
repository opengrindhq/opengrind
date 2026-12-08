import java.util.ArrayList;
import java.util.List;

/** Characters written left to right along one row, spaces included. */
class Text implements Shape {
    final int x;
    final int y;
    final String text;

    Text(int x, int y, String text) {
        this.x = x;
        this.y = y;
        this.text = text;
    }

    static Text of(int x, int y, String text) {
        return text != null && !text.isEmpty() && text.indexOf('\n') < 0 ? new Text(x, y, text) : null;
    }

    @Override
    public List<Cell> cells() {
        List<Cell> out = new ArrayList<>();
        for (int i = 0; i < text.length(); i++) {
            out.add(new Cell(x + i, y, text.charAt(i)));
        }
        return out;
    }

    @Override
    public boolean covers(int px, int py) {
        return py == y && px >= x && px < x + text.length();
    }

    @Override
    public Shape moved(int dx, int dy) {
        return new Text(x + dx, y + dy, text);
    }
}
