class Solution {
    public String shiftingLetters(String s, int[][] shifts) {
        char[] chars = s.toCharArray();
        for (int[] shift : shifts) {
            int start = shift[0], end = shift[1];
            int step = shift[2] == 1 ? 1 : -1;
            for (int i = start; i <= end; i++) {
                chars[i] = (char) ('a' + (chars[i] - 'a' + step + 26) % 26);
            }
        }
        return new String(chars);
    }
}
