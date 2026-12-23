class Solution {
    public int countSubarraysWithXor(int[] arr, int target) {
        Map<Integer, Integer> counts = new HashMap<>(); // how many times each running XOR came up
        counts.put(0, 1); // the empty start counts once
        int running = 0, total = 0;
        for (int value : arr) {
            running ^= value;
            int need = running ^ target; // the running XOR just before a subarray that ends here and gives target
            int found = counts.getOrDefault(need, 0);
            total += found;
            counts.merge(running, 1, Integer::sum);
        }
        return total;
    }
}
