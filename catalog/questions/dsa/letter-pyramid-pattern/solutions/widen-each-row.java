class Solution {
    public List<String> printPyramid(int n) {
        int width = 2 * n - 1;
        List<String> rows = new ArrayList<>();
        for (int i = 1; i <= n; i++) {
            StringBuilder letters = new StringBuilder();
            for (int k = 0; k < i; k++) {
                if (k > 0) letters.append(' ');
                letters.append((char) ('A' + k));
            }
            rows.add(letters.toString());
        }
        for (int i = 1; i <= n; i++) {
            String row = rows.get(i - 1);
            while (row.length() < width) {
                row = " " + row + " ";  // copies the whole row to add two spaces
                rows.set(i - 1, row);
            }
        }
        return rows;
    }
}
