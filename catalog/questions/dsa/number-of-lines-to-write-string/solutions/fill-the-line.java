class Solution {
    public int[] numberOfLines(int[] widths, String s) {
        int lines = 1;
        int width = 0;
        for (char ch : s.toCharArray()) {
            int w = widths[ch - 'a'];
            int needed = width + w;
            if (needed > 100) {
                lines++;
                width = w;
            } else {
                width = needed;
            }
        }
        return new int[] {lines, width};
    }
}
