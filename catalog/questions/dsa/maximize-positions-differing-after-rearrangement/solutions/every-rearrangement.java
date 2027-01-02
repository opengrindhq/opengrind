import java.util.Arrays;

class Solution {
    public int maxDifferingPositions(String s) {
        int n = s.length();
        char[] t = s.toCharArray();
        Arrays.sort(t);
        int best = 0;
        while (true) {
            int changed = 0;
            for (int k = 0; k < n; k++) {
                if (t[k] != s.charAt(k)) {
                    changed++;
                }
            }
            best = Math.max(best, changed);

            // Step to the next order, the way a dictionary lists them.
            int i = n - 2;
            while (i >= 0 && t[i] >= t[i + 1]) {
                i--;
            }
            if (i < 0) {
                return best;
            }
            int j = n - 1;
            while (t[j] <= t[i]) {
                j--;
            }
            swap(t, i, j);
            for (int left = i + 1, right = n - 1; left < right; left++, right--) {
                swap(t, left, right);
            }
        }
    }

    private void swap(char[] t, int a, int b) {
        char held = t[a];
        t[a] = t[b];
        t[b] = held;
    }
}
