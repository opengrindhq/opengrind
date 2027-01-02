import java.util.ArrayList;
import java.util.List;

class Solution {
    public int[] firstLast(String s, char c) {
        List<Integer> positions = new ArrayList<>();
        for (int i = 0; i < s.length(); i++) {
            if (s.charAt(i) == c) positions.add(i);
        }
        if (positions.isEmpty()) return new int[0];
        return new int[]{positions.get(0), positions.get(positions.size() - 1)};
    }
}
