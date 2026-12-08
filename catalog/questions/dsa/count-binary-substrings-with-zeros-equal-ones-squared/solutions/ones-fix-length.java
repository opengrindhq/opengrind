class Solution {
    public int countZeroSquareSubstrings(String s) {
        int n = s.length();
        int[] prefix = new int[n + 1];
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + (s.charAt(i) == '1' ? 1 : 0);
        int total = 0;
        for (int k = 1; k * (k + 1) <= n; k++) {
            int length = k * (k + 1);
            for (int start = 0; start + length <= n; start++)
                if (prefix[start + length] - prefix[start] == k) total++;
        }
        return total;
    }
}
