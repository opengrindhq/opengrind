class Solution {
    public String shiftingLetters(String s, int[][] shifts) {
        int n = s.length();
        int[] changes = new int[n + 1];
        for (int[] shift : shifts) {
            int step = shift[2] == 1 ? 1 : -1;
            changes[shift[0]] += step;
            changes[shift[1] + 1] -= step;
        }
        char[] out = s.toCharArray();
        int net = 0;
        for (int i = 0; i < n; i++) {
            net += changes[i];
            int letter = ((s.charAt(i) - 'a' + net) % 26 + 26) % 26;
            out[i] = (char) ('a' + letter);
        }
        return new String(out);
    }
}
