class Solution {
    public List<List<Integer>> groupDuplicateIndices(int[] nums) {
        TreeSet<Integer> values = new TreeSet<>();
        for (int num : nums) values.add(num);
        List<List<Integer>> rows = new ArrayList<>();
        for (int value : values) {
            List<Integer> positions = new ArrayList<>();
            for (int i = 0; i < nums.length; i++) {
                if (nums[i] == value) positions.add(i);
            }
            if (positions.size() > 1) {
                List<Integer> row = new ArrayList<>();
                row.add(value);
                row.addAll(positions);
                rows.add(row);
            }
        }
        return rows;
    }
}
