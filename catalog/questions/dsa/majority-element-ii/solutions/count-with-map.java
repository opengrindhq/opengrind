class Solution {
    public List<Integer> majorityElement(int[] nums) {
        int n = nums.length;
        Map<Integer, Integer> counts = new HashMap<>();
        for (int value : nums) {
            int count = counts.getOrDefault(value, 0) + 1;
            counts.put(value, count);
        }
        List<Integer> result = new ArrayList<>();
        for (int value : counts.keySet()) {
            int count = counts.get(value);
            int tripled = 3 * count;
            if (tripled > n) result.add(value);
        }
        return result;
    }
}
