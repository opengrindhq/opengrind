class Solution {
    public String shiftingLetters(String s, int[] shifts) {
        char[] out = s.toCharArray();
        for (int i = 0; i < out.length; i++) {
            int shift = shifts[i];
            // The shift at index i moves every letter from 0 through i.
            for (int j = 0; j <= i; j++) {
                out[j] = (char) ('a' + (out[j] - 'a' + shift) % 26);
            }
        }
        return new String(out);
    }
}
