import java.util.ArrayList;
import java.util.List;

class Solution {
    public int[] numberOfAlternatingGroups(int[] colors, int[][] queries) {
        int n = colors.length;
        int[] col = colors.clone();
        int[] differs = new int[n];
        List<Integer> answers = new ArrayList<>();
        for (int[] q : queries) {
            if (q[0] == 2) {
                col[q[1]] = q[2];
                continue;
            }
            int size = q[1];
            // differs[p] is 1 when tile p and the tile after it have different colours.
            for (int p = 0; p < n; p++) differs[p] = col[p] != col[(p + 1) % n] ? 1 : 0;
            // A group of `size` tiles starting at `start` alternates when its size - 1 pairs all differ.
            int window = 0;
            for (int t = 0; t < size - 1; t++) window += differs[t];
            int count = 0;
            for (int start = 0; start < n; start++) {
                if (window == size - 1) count++;
                window += differs[(start + size - 1) % n] - differs[start];
            }
            answers.add(count);
        }

        int[] result = new int[answers.size()];
        for (int i = 0; i < result.length; i++) result[i] = answers.get(i);
        return result;
    }
}
