class Solution {
    public int numberOfSubstrings(String s) {
        int n = s.length();
        int total = 0;
        for (int start = 0; start < n; start++) {
            int zeros = 0;
            int ones = 0;
            for (int end = start; end < n; end++) {
                if (s.charAt(end) == '0') zeros++;
                else ones++;
                int need = zeros * zeros;
                if (ones >= need) total++;
            }
        }
        return total;
    }
}
