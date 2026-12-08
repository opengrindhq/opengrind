class Solution {
    public List<String> hollowRectangle(int height, int breadth) {
        List<String> rows = new ArrayList<>();
        for (int r = 0; r < height; r++) {
            StringBuilder row = new StringBuilder();
            if (r == 0 || r == height - 1 || breadth == 1) {
                for (int c = 0; c < breadth; c++) row.append('*');
            } else {
                row.append('*');
                for (int c = 0; c < breadth - 2; c++) row.append(' ');
                row.append('*');
            }
            rows.add(row.toString());
        }
        return rows;
    }
}
