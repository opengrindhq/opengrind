class Solution {
    public int countBinarySubstrings(String s) {
        int n = s.length();
        int total = 0;
        for (int i = 0; i < n; i++) {
            for (int j = i + 2; j <= n; j += 2) {
                int half = (j - i) / 2;
                String sub = s.substring(i, j);
                if (sub.equals("0".repeat(half) + "1".repeat(half)) || sub.equals("1".repeat(half) + "0".repeat(half))) {
                    total++;
                }
            }
        }
        return total;
    }
}
