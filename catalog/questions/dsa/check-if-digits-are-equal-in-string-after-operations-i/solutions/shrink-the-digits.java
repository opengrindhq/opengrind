class Solution {
    public boolean hasSameDigits(String s) {
        int[] d = new int[s.length()];
        for (int i = 0; i < s.length(); i++) d[i] = s.charAt(i) - '0';
        int n = d.length;
        while (n > 2) {
            // Each d[i] reads d[i + 1] before that one is overwritten, so the update runs in place.
            for (int i = 0; i + 1 < n; i++) d[i] = (d[i] + d[i + 1]) % 10;
            n--;
        }
        return d[0] == d[1];
    }
}
