class Solution {
    public List<String> alphabetTriangle(int n) {
        List<String> rows = new ArrayList<>();
        for (int i = 1; i <= n; i++) {
            int skip = i - 1;
            int walked = skip + i;
            char letter = 'A';
            StringBuilder row = new StringBuilder();
            for (int step = 0; step < walked; step++) {
                if (step >= skip) {
                    row.append(letter);
                }
                letter++;
            }
            rows.add(row.toString());
        }
        return rows;
    }
}
