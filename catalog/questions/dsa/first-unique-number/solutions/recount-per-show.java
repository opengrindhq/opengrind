import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

class FirstUnique {
    private final List<Integer> line = new ArrayList<>();  // every value in arrival order

    public FirstUnique(int[] nums) {
        for (int value : nums) line.add(value);
    }

    public int showFirstUnique() {
        Map<Integer, Integer> counts = new HashMap<>();
        for (int value : line) counts.merge(value, 1, Integer::sum);
        for (int i = 0; i < line.size(); i++) {
            if (counts.get(line.get(i)) == 1) return line.get(i);
        }
        return -1;
    }

    public void add(int value) {
        line.add(value);
    }
}
