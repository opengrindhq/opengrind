class Solution {
    public String tenthLine(String text) {
        int start = 0;
        for (int i = 0; i < 9; i++) {
            int newline = text.indexOf('\n', start);
            if (newline == -1) return "";
            start = newline + 1;
        }
        int end = text.indexOf('\n', start);
        return end == -1 ? text.substring(start) : text.substring(start, end);
    }
}
