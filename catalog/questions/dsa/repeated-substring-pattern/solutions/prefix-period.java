class Solution {
    public boolean repeatedSubstringPattern(String s) {
        int n = s.length();
        int[] border = new int[n];
        int k = 0;
        for (int i = 1; i < n; i++) {
            while (k > 0 && s.charAt(i) != s.charAt(k)) {
                k = border[k - 1];
            }
            if (s.charAt(i) == s.charAt(k)) {
                k++;
            }
            border[i] = k;
        }
        int period = n - border[n - 1];
        int spare = n % period;
        return border[n - 1] > 0 && spare == 0;
    }
}
