class Solution {
    public boolean[] allowRequests(int capacity, int refillPerSecond, int[] timestamps) {
        // Tokens are counted in thousandths, so partial refills stay exact whole numbers.
        long limit = (long) capacity * 1000;
        int last = 0;
        long tokens = limit;
        boolean[] answers = new boolean[timestamps.length];
        for (int i = 0; i < timestamps.length; i++) {
            int t = timestamps[i];
            int gap = t - last;
            last = t;
            long earned = (long) gap * refillPerSecond;
            long level = Math.min(limit, tokens + earned);
            tokens = level;
            if (level >= 1000) {
                tokens -= 1000;
                answers[i] = true;
            }
        }
        return answers;
    }
}
