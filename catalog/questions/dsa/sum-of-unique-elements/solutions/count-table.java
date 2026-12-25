class Solution {
    public int sumOfUnique(int[] nums) {
        Map<Integer, Integer> counts = new HashMap<>();
        for (int value : nums) {
            int count = counts.getOrDefault(value, 0) + 1;
            counts.put(value, count);
        }
        int total = 0;
        for (Map.Entry<Integer, Integer> entry : counts.entrySet()) {
            int value = entry.getKey();
            int count = entry.getValue();
            if (count == 1) {
                total += value;
            }
        }
        return total;
    }
}
