class Solution {
    public String readSlanted(String encodedText, int rows) {
        int cols = encodedText.length() / rows;
        StringBuilder out = new StringBuilder();
        for (int start = 0; start < cols; start++) {
            int row = 0, col = start;
            while (row < rows && col < cols) {
                int position = row * cols + col;
                out.append(encodedText.charAt(position));
                row++;
                col++;
            }
        }
        int end = out.length();
        while (end > 0 && out.charAt(end - 1) == ' ') end--;
        return out.substring(0, end);
    }
}
