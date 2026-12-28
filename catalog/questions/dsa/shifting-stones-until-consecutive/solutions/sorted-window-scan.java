import java.util.Arrays;

class Solution {
    public int[] stoneMoves(int[] stones) {
        int[] s = stones.clone();
        Arrays.sort(s);
        int n = s.length;
        int most = Math.max(s[n - 2] - s[0] - (n - 2), s[n - 1] - s[1] - (n - 2));
        int least = n;
        int j = 0;
        for (int i = 0; i < n; i++) {
            int end = s[i] + n - 1;
            while (j + 1 < n && s[j + 1] <= end) j++;
            int count = j - i + 1;
            int moves = (count == n - 1 && s[j] - s[i] + 1 == n - 1) ? 2 : n - count;
            least = Math.min(least, moves);
        }
        return new int[] {least, most};
    }
}
