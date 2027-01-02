class Solution {
    public List<String> printPyramid(int n) {
        List<String> rows = new ArrayList<>();
        for (int i = 1; i <= n; i++) {
            StringBuilder letters = new StringBuilder();
            for (int k = 0; k < i; k++) {
                if (k > 0) letters.append(' ');
                letters.append((char) ('A' + k));
            }
            int side = n - i;  // one space on each side for every row still below
            String pad = " ".repeat(side);
            rows.add(pad + letters + pad);
        }
        return rows;
    }
}
