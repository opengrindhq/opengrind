class Solution {
    public int maxConsecutiveOnes(String s, int k) {
        int n = s.length();
        int[] zeros = new int[n + 2];
        int m = 0;
        zeros[m++] = -1;
        for (int i = 0; i < n; i++) {
            if (s.charAt(i) == '0') zeros[m++] = i;
        }
        zeros[m++] = n;
        if (m == 2) return n;
        int best = 0, left = 1;
        for (int right = 1; right < m - 1; right++) {
            while (zeros[right] - zeros[left] + 1 > k) left++;
            best = Math.max(best, zeros[right + 1] - zeros[left - 1] - 1);
        }
        return best;
    }
}
