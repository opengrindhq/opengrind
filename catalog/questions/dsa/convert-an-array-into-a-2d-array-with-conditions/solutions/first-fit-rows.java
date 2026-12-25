class Solution {
    public List<List<Integer>> findMatrix(int[] nums) {
        List<List<Integer>> rows = new ArrayList<>();
        for (int x : nums) {
            boolean joined = false;
            for (List<Integer> row : rows) {
                if (!row.contains(x)) {
                    row.add(x);
                    joined = true;
                    break;
                }
            }
            if (!joined) rows.add(new ArrayList<>(List.of(x)));
        }
        return rows;
    }
}
