import java.util.ArrayList;
import java.util.List;

class Solution {
    public int findLatestStep(int[] arr, int m) {
        int n = arr.length;
        int[] row = new int[n + 1]; // row[i] is 1 once cell i is filled; cell 0 is not used
        int last = -1;
        for (int step = 1; step <= n; step++) {
            int pos = arr[step - 1];
            row[pos] = 1;
            // Read the whole row and measure every group in it.
            List<Integer> sizes = new ArrayList<>();
            int size = 0;
            for (int cell = 1; cell <= n; cell++) {
                if (row[cell] == 1) {
                    size++;
                } else if (size > 0) {
                    sizes.add(size);
                    size = 0;
                }
            }
            if (size > 0) sizes.add(size); // the group that reaches the end of the row
            if (sizes.contains(m)) last = step;
        }
        return last;
    }
}
