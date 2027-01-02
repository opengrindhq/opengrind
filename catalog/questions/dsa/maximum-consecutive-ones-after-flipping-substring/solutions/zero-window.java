class Solution {
    public int maxConsecutiveOnes(String s, int k) {
        int n = s.length();
        // Zero positions, with -1 and n standing in for the two edges of the string.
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
            int first = zeros[left];
            int last = zeros[right];
            // One stretch must reach from the first zero of the group to the last.
            while (last - first + 1 > k) {
                left++;
                first = zeros[left];
            }
            int before = zeros[left - 1];
            int after = zeros[right + 1];
            int length = after - before - 1; // the boxes strictly between the two zeros left alone
            best = Math.max(best, length);
        }
        return best;
    }
}
