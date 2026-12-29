class Solution {
    public int firstUnique(int[] nums) {
        Map<Integer, Integer> counts = new HashMap<>();
        for (int value : nums) {
            int count = counts.getOrDefault(value, 0) + 1;
            counts.put(value, count);
        }
        for (int value : nums) {  // the list again, to keep its order
            int count = counts.get(value);
            if (count == 1) return value;
        }
        return -1;
    }
}
