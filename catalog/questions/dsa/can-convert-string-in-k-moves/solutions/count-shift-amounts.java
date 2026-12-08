class Solution {
    public boolean canConvertString(String s, String t, int k) {
        if (s.length() != t.length()) return false;
        int[] needed = new int[26];
        for (int i = 0; i < s.length(); i++) {
            int d = ((t.charAt(i) - s.charAt(i)) % 26 + 26) % 26;
            if (d != 0) needed[d]++;
        }
        for (int d = 1; d < 26; d++) {
            long usable = k >= d ? (long) (k - d) / 26 + 1 : 0;
            if (needed[d] > usable) return false;
        }
        return true;
    }
}
