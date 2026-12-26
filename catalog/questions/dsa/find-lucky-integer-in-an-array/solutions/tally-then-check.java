class Solution {
    public int findLucky(int[] arr) {
        Map<Integer, Integer> freq = new HashMap<>();
        for (int x : arr) {
            int count = freq.getOrDefault(x, 0) + 1;
            freq.put(x, count);
        }
        int best = -1;
        for (Map.Entry<Integer, Integer> entry : freq.entrySet()) {
            int value = entry.getKey();
            int count = entry.getValue();
            if (value == count && value > best) best = value;
        }
        return best;
    }
}
