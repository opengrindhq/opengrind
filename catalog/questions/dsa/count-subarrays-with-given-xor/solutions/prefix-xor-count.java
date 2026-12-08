class Solution {
    public int countSubarraysWithXor(int[] arr, int target) {
        Map<Integer, Integer> counts = new HashMap<>();
        counts.put(0, 1);
        int running = 0, total = 0;
        for (int value : arr) {
            running ^= value;
            total += counts.getOrDefault(running ^ target, 0);
            counts.merge(running, 1, Integer::sum);
        }
        return total;
    }
}
