import java.util.ArrayList;
import java.util.Collections;
import java.util.List;

class Solution {
    public List<List<Integer>> generate(int numRows) {
        List<List<Integer>> rows = new ArrayList<>();
        for (int i = 0; i < numRows; i++) {
            // Both ends are 1; the middle is written below.
            List<Integer> row = new ArrayList<>(Collections.nCopies(i + 1, 1));
            for (int j = 1; j < i; j++) {
                int aboveLeft = rows.get(i - 1).get(j - 1);
                int above = rows.get(i - 1).get(j);
                row.set(j, aboveLeft + above);
            }
            rows.add(row);
        }
        return rows;
    }
}
