import java.util.ArrayList;
import java.util.List;

class Solution {
    public int[] alternatingDoublingJumps(int[] arr, int start, int x) {
        int[] a = arr.clone();
        int n = a.length;
        int p = start;
        boolean goLeft = true;
        while (true) {
            int value = a[p];
            int target = 2 * value;
            List<Integer> matches = new ArrayList<>();
            for (int k = 0; k < n; k++) {
                boolean onSide = goLeft ? k < p : k > p;
                if (onSide && a[k] == target) matches.add(k);
            }
            if (matches.isEmpty()) return a;
            // Matches are in index order, so the nearest is last on the left and first on the right.
            int found = goLeft ? matches.get(matches.size() - 1) : matches.get(0);
            int raised = value + x;
            a[p] = raised;
            p = found;
            goLeft = !goLeft;
        }
    }
}
