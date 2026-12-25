class Solution {
    public int countHomogenous(String s) {
        final long MOD = 1_000_000_007L;
        long total = 0;
        for (int i = 0; i < s.length(); i++) {
            int j = i;
            while (j < s.length() && s.charAt(j) == s.charAt(i)) {
                total += 1;
                j += 1;
            }
        }
        return (int) (total % MOD);
    }
}
