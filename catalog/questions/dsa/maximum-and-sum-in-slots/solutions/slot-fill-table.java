class Solution {
    public int maxAndSum(int[] nums, int numSlots) {
        int states = 1;
        for (int i = 0; i < numSlots; i++) states *= 3;
        // Digit k of a state (base 3) is how many numbers slot k + 1 holds.
        int[] best = new int[states];
        Arrays.fill(best, -1);
        best[0] = 0;
        for (int x : nums) {
            int[] next = new int[states];
            Arrays.fill(next, -1);
            for (int state = 0; state < states; state++) {
                if (best[state] < 0) continue;
                int weight = 1;
                for (int slot = 1; slot <= numSlots; slot++) {
                    if ((state / weight) % 3 < 2) {
                        int target = state + weight;
                        next[target] = Math.max(next[target], best[state] + (x & slot));
                    }
                    weight *= 3;
                }
            }
            best = next;
        }
        int answer = 0;
        for (int v : best) answer = Math.max(answer, v);
        return answer;
    }
}
