class Solution {
    public int numSub(String s) {
        final long MOD = 1000000007L;
        long run = 0, total = 0;
        for (int i = 0; i < s.length(); i++) {
            run = s.charAt(i) == '1' ? run + 1 : 0;
            total += run;
        }
        return (int) (total % MOD);
    }
}
