class Solution {
    public int maxFrequency(int[] nums, int k, int numOperations) {
        int top = Arrays.stream(nums).max().getAsInt();
        int lowest = Arrays.stream(nums).min().getAsInt();
        int[] count = new int[top + 1];
        for (int v : nums) count[v]++;
        // atMost[v] is how many elements are at most v.
        int[] atMost = new int[top + 1];
        int running = 0;
        for (int v = 0; v <= top; v++) {
            running += count[v];
            atMost[v] = running;
        }
        int best = 0;
        for (int target = lowest - k; target <= top + k; target++) {
            int high = Math.min(target + k, top);
            if (high < 0) continue;
            int below = target - k - 1;
            int window = atMost[high] - (below >= 0 ? atMost[below] : 0);
            int equal = (target >= 0 && target <= top) ? count[target] : 0;
            best = Math.max(best, Math.min(equal + numOperations, window));
        }
        return best;
    }
}
