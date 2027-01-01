class Solution {
    public int countZeroSquareSubstrings(String s) {
        int n = s.length();
        int total = 0;
        for (int start = 0; start < n; start++) {
            int ones = 0;
            for (int end = start; end < n; end++) {
                if (s.charAt(end) == '1') ones++;
                int length = end - start + 1;
                int zeros = length - ones;
                int needed = ones * ones;
                if (zeros == needed) total++;
            }
        }
        return total;
    }
}
