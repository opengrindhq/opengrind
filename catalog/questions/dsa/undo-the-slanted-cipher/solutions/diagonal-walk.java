class Solution {
    public String readSlanted(String encodedText, int rows) {
        int cols = encodedText.length() / rows;
        StringBuilder out = new StringBuilder();
        for (int start = 0; start < cols; start++) {
            int r = 0, c = start;
            while (r < rows && c < cols) {
                out.append(encodedText.charAt(r * cols + c));
                r++;
                c++;
            }
        }
        int end = out.length();
        while (end > 0 && out.charAt(end - 1) == ' ') end--;
        return out.substring(0, end);
    }
}
