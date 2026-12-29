class Solution {
    public int mostFrequent(int[] nums, int key) {
        Map<Integer, Integer> counts = new HashMap<>();
        for (int i = 0; i + 1 < nums.length; i++) {  // the last number has nothing after it
            int number = nums[i], follower = nums[i + 1];
            if (number == key) {
                int times = counts.getOrDefault(follower, 0) + 1;
                counts.put(follower, times);
            }
        }
        int best = -1, most = 0;
        for (Map.Entry<Integer, Integer> entry : counts.entrySet()) {
            int value = entry.getKey(), count = entry.getValue();
            if (count > most) {
                best = value;
                most = count;
            }
        }
        return best;
    }
}
