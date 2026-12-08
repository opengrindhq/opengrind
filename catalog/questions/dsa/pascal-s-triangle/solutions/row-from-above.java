class Solution {
    public List<List<Integer>> generate(int numRows) {
        List<List<Integer>> rows = new ArrayList<>();
        for (int i = 0; i < numRows; i++) {
            List<Integer> row = new ArrayList<>();
            for (int j = 0; j <= i; j++) {
                row.add(1);
            }
            if (i > 0) {
                List<Integer> above = rows.get(i - 1);
                for (int j = 1; j < i; j++) {
                    row.set(j, above.get(j - 1) + above.get(j));
                }
            }
            rows.add(row);
        }
        return rows;
    }
}
