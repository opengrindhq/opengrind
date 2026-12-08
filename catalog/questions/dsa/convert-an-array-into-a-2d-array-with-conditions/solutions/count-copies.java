class Solution {
    public List<List<Integer>> findMatrix(int[] nums) {
        List<List<Integer>> rows = new ArrayList<>();
        Map<Integer, Integer> placed = new HashMap<>();  // value -> copies placed so far
        for (int x : nums) {
            int r = placed.getOrDefault(x, 0);
            if (r == rows.size()) rows.add(new ArrayList<>());
            rows.get(r).add(x);
            placed.put(x, r + 1);
        }
        return rows;
    }
}
