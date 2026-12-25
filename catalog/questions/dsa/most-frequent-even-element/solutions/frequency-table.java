class Solution {
    public int mostFrequentEven(int[] nums) {
        Map<Integer, Integer> counts = new HashMap<>();
        for (int x : nums) {
            int remainder = x % 2;
            if (remainder == 0) {
                int count = counts.getOrDefault(x, 0) + 1;
                counts.put(x, count);
            }
        }
        if (counts.isEmpty()) {
            return -1;
        }
        int bestVal = -1;
        int bestCount = -1;
        for (Map.Entry<Integer, Integer> entry : counts.entrySet()) {
            int val = entry.getKey();
            int count = entry.getValue();
            if (count > bestCount || (count == bestCount && val < bestVal)) {
                bestCount = count;
                bestVal = val;
            }
        }
        return bestVal;
    }
}
