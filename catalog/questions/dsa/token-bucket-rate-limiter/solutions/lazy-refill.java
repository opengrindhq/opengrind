class Solution {
    public boolean[] allowRequests(int capacity, int refillPerSecond, int[] timestamps) {
        // Tokens are counted in thousandths, so partial refills stay exact whole numbers.
        long limit = (long) capacity * 1000;
        long tokens = limit;
        long last = 0;
        boolean[] answers = new boolean[timestamps.length];
        for (int i = 0; i < timestamps.length; i++) {
            long t = timestamps[i];
            tokens = Math.min(limit, tokens + (t - last) * refillPerSecond);
            last = t;
            if (tokens >= 1000) {
                tokens -= 1000;
                answers[i] = true;
            }
        }
        return answers;
    }
}
