class Solution {
    public String shiftingLetters(String s, int[] shifts) {
        char[] out = s.toCharArray();
        int total = 0;
        for (int i = out.length - 1; i >= 0; i--) {
            // Letter i is moved by every shift from index i onward.
            int full = total + shifts[i];
            total = full % 26;
            out[i] = (char) ('a' + (out[i] - 'a' + total) % 26);
        }
        return new String(out);
    }
}
