class Solution {
    public int countOriginal(String s) {
        final long MOD = 1000000007L;
        long ans = 1;
        int n = s.length();
        int i = 0;
        while (i < n) {
            int j = i;
            while (j < n && s.charAt(j) == s.charAt(i)) j++;
            ans = ans * (j - i) % MOD;
            i = j;
        }
        return (int) ans;
    }
}
