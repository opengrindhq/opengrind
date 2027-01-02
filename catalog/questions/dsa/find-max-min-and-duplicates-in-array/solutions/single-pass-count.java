class Solution {
    public List<List<Integer>> findMaxMinDuplicates(int[] nums) {
        Map<Integer, Integer> counts = new TreeMap<>();
        int greatest = nums[0], smallest = nums[0];
        for (int value : nums) {
            int copies = counts.getOrDefault(value, 0) + 1;
            counts.put(value, copies);
            greatest = Math.max(greatest, value);
            smallest = Math.min(smallest, value);
        }
        List<Integer> duplicates = new ArrayList<>();
        for (Map.Entry<Integer, Integer> entry : counts.entrySet()) {
            if (entry.getValue() > 1) duplicates.add(entry.getKey());
        }
        List<List<Integer>> result = new ArrayList<>();
        result.add(Arrays.asList(greatest, smallest));
        result.add(duplicates);
        return result;
    }
}
