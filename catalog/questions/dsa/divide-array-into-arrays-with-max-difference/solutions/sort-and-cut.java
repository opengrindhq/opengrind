class Solution {
    public List<List<Integer>> divideArray(int[] nums, int k) {
        int[] values = nums.clone();
        Arrays.sort(values);
        List<List<Integer>> groups = new ArrayList<>();
        for (int i = 0; i < values.length; i += 3) {
            // Sorted, the group holding the smallest value is the three smallest; if any split works, this one does.
            if (values[i + 2] - values[i] > k) return new ArrayList<>();
            groups.add(Arrays.asList(values[i], values[i + 1], values[i + 2]));
        }
        return groups;
    }
}
