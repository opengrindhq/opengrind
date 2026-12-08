class Solution {
    public List<List<Integer>> groupDuplicateIndices(int[] nums) {
        TreeMap<Integer, List<Integer>> positions = new TreeMap<>();
        for (int i = 0; i < nums.length; i++) {
            positions.computeIfAbsent(nums[i], k -> new ArrayList<>()).add(i);
        }
        List<List<Integer>> rows = new ArrayList<>();
        for (Map.Entry<Integer, List<Integer>> entry : positions.entrySet()) {
            if (entry.getValue().size() > 1) {
                List<Integer> row = new ArrayList<>();
                row.add(entry.getKey());
                row.addAll(entry.getValue());
                rows.add(row);
            }
        }
        return rows;
    }
}
