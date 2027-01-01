class Solution {
    public int countKConstraintSubstrings(String s, int k) {
        int n = s.length();
        int[] zeros = new int[n + 1];
        int[] ones = new int[n + 1];
        for (int i = 0; i < n; i++) {
            zeros[i + 1] = zeros[i] + (s.charAt(i) == '0' ? 1 : 0);
            ones[i + 1] = ones[i] + (s.charAt(i) == '1' ? 1 : 0);
        }
        int total = 0;
        int firstZero = 0, firstOne = 0;
        for (int end = 0; end < n; end++) {
            while (zeros[end + 1] - zeros[firstZero] > k) {
                firstZero++;
            }
            while (ones[end + 1] - ones[firstOne] > k) {
                firstOne++;
            }
            int start = Math.min(firstZero, firstOne);  // one limit is enough, so the smaller edge decides
            int good = end - start + 1;
            total += good;
        }
        return total;
    }
}
