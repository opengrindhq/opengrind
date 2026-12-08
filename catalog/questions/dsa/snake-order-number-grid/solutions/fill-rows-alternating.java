class Solution {
    public List<String> snakeGrid(int n) {
        List<String> rows = new ArrayList<>();
        for (int r = 0; r < n; r++) {
            int start = r * n + 1;
            StringBuilder line = new StringBuilder();
            for (int k = 0; k < n; k++) {
                int v = (r % 2 == 0) ? start + k : start + (n - 1 - k);
                if (k > 0) line.append(' ');
                line.append(v);
            }
            rows.add(line.toString());
        }
        return rows;
    }
}
