class Solution {
    public List<List<Integer>> groupDuplicateIndices(int[] nums) {
        TreeMap<Integer, List<Integer>> positions = new TreeMap<>();
        for (int i = 0; i < nums.length; i++) {
            positions.computeIfAbsent(nums[i], k -> new ArrayList<>()).add(i);
        }
        List<List<Integer>> rows = new ArrayList<>();
        for (int key : positions.keySet()) {
            List<Integer> spots = positions.get(key);
            if (spots.size() > 1) {
                List<Integer> row = new ArrayList<>();
                row.add(key);
                row.addAll(spots);
                rows.add(row);
            }
        }
        return rows;
    }
}
