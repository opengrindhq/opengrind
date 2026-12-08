class Solution {
    public int[] getSneakyNumbers(int[] nums) {
        Set<Integer> seen = new HashSet<>();
        List<Integer> sneaky = new ArrayList<>();
        for (int value : nums) {
            if (seen.contains(value)) {
                sneaky.add(value);
            } else {
                seen.add(value);
            }
        }
        int[] result = new int[sneaky.size()];
        for (int i = 0; i < result.length; i++) {
            result[i] = sneaky.get(i);
        }
        return result;
    }
}
