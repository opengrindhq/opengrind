class Solution {
    public int[] getSneakyNumbers(int[] nums) {
        Set<Integer> seen = new HashSet<>();
        List<Integer> sneaky = new ArrayList<>();
        for (int i = 0; i < nums.length; i++) {
            int value = nums[i];
            if (seen.contains(value)) {
                sneaky.add(value);
            } else {
                seen.add(value);
            }
        }
        int[] result = new int[sneaky.size()];
        for (int j = 0; j < result.length; j++) {
            result[j] = sneaky.get(j);
        }
        return result;
    }
}
