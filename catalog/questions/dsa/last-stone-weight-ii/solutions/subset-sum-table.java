class Solution {
    public int lastStoneWeight(int[] stones) {
        int total = 0;
        for (int weight : stones) total += weight;
        boolean[] reachable = new boolean[total + 1];  // reachable[s]: some pile of the stones so far weighs exactly s
        reachable[0] = true;
        for (int weight : stones) {
            for (int s = total; s >= weight; s--) {  // downward, so a stone never builds on itself
                int rest = s - weight;
                if (reachable[rest]) reachable[s] = true;
            }
        }
        // The two piles are closest when the lighter one is as heavy as it can be.
        int gap = total;
        for (int lighter = 0; lighter <= total / 2; lighter++) {
            if (reachable[lighter]) {
                int other = total - lighter;
                gap = other - lighter;
            }
        }
        return gap;
    }
}
