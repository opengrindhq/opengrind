class Solution {
    public List<List<Integer>> findMaxMinDuplicates(int[] nums) {
        int greatest = nums[0], smallest = nums[0];
        List<Integer> duplicates = new ArrayList<>();
        for (int i = 0; i < nums.length; i++) {
            int value = nums[i];
            greatest = Math.max(greatest, value);
            smallest = Math.min(smallest, value);
            boolean found = false;
            for (int j = i + 1; j < nums.length; j++) {
                if (nums[j] == value) found = true;
            }
            if (found && !duplicates.contains(value)) duplicates.add(value);
        }
        Collections.sort(duplicates);
        List<List<Integer>> result = new ArrayList<>();
        result.add(Arrays.asList(greatest, smallest));
        result.add(duplicates);
        return result;
    }
}
