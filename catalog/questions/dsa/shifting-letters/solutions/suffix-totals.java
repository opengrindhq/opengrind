class Solution {
    public String shiftingLetters(String s, int[] shifts) {
        char[] out = s.toCharArray();
        int total = 0;
        for (int i = out.length - 1; i >= 0; i--) {
            // Letter i is moved by every operation from index i onward.
            total = (total + shifts[i]) % 26;
            out[i] = (char) ('a' + (out[i] - 'a' + total) % 26);
        }
        return new String(out);
    }
}
