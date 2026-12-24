import java.util.ArrayList;
import java.util.List;

class Vector2D {
    private final List<Integer> values = new ArrayList<>();  // every value, in the order it comes out
    private int pos = 0;

    public Vector2D(int[][] vec) {
        for (int[] row : vec) {
            for (int value : row) {
                values.add(value);
            }
        }
    }

    public int next() {
        int value = values.get(pos);
        pos++;
        return value;
    }

    public boolean hasNext() {
        return pos < values.size();
    }
}
