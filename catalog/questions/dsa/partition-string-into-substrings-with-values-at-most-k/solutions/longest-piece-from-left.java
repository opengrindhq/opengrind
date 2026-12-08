class Solution {
    public int minimumPartition(String s, int k) {
        int n = s.length(), pieces = 0, i = 0;
        while (i < n) {
            long value = 0;
            int j = i;
            while (j < n && value * 10 + (s.charAt(j) - '0') <= k) {
                value = value * 10 + (s.charAt(j) - '0');
                j++;
            }
            if (j == i) return -1;
            pieces++;
            i = j;
        }
        return pieces;
    }
}
