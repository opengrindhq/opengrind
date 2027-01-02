class Solution {
    public int countOriginal(String s) {
        final long MOD = 1000000007L;
        long ans = 1;
        int n = s.length();
        int i = 0;
        while (i < n) {
            int j = i;
            while (j < n && s.charAt(j) == s.charAt(i)) j++;
            int size = j - i; // letters in this block, and the choices it gives
            ans = ans * size % MOD;
            i = j;
        }
        return (int) ans;
    }
}
