class Solution {
    public String shiftingLetters(String s, int[][] shifts) {
        int n = s.length();
        int[] changes = new int[n + 1];
        for (int[] shift : shifts) {
            int step = shift[2] == 1 ? 1 : -1;
            int start = shift[0];
            int past = shift[1] + 1; // the first letter after the range
            changes[start] += step;
            changes[past] -= step;
        }
        char[] out = s.toCharArray();
        int net = 0;
        for (int i = 0; i < n; i++) {
            net += changes[i];
            int place = s.charAt(i) - 'a';
            int moved = place + net;
            int letter = (moved % 26 + 26) % 26; // % can be negative here, so add 26 and wrap again
            out[i] = (char) ('a' + letter);
        }
        return new String(out);
    }
}
