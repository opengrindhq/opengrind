class Solution {
    public int[] getSneakyNumbers(int[] nums) {
        int[] ordered = nums.clone();
        Arrays.sort(ordered);
        List<Integer> sneaky = new ArrayList<>();
        for (int i = 1; i < ordered.length; i++) {
            int before = ordered[i - 1];
            int value = ordered[i];
            if (value == before) {
                sneaky.add(value);
            }
        }
        int[] result = new int[sneaky.size()];
        for (int j = 0; j < result.length; j++) {
            result[j] = sneaky.get(j);
        }
        return result;
    }
}
