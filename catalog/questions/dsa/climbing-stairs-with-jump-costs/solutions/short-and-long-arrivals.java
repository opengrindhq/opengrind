class Solution {
    public int minClimbCost(int stairs, int costOne, int costTwo, int costThree) {
        final long INF = 1L << 60;
        long[] shortArrival = new long[stairs + 1];
        long[] longArrival = new long[stairs + 1];
        Arrays.fill(shortArrival, INF);
        Arrays.fill(longArrival, INF);
        shortArrival[0] = 0;  // the ground: any jump may start here
        for (int i = 1; i <= stairs; i++) {
            // A 1-step jump may follow any jump.
            long before = Math.min(shortArrival[i - 1], longArrival[i - 1]);
            long byOne = before + costOne;
            shortArrival[i] = byOne;
            // A long jump may not follow a long jump, so it reads shortArrival only.
            long byTwo = i >= 2 ? shortArrival[i - 2] + costTwo : INF;
            long byThree = i >= 3 ? shortArrival[i - 3] + costThree : INF;
            long byLong = Math.min(byTwo, byThree);
            longArrival[i] = byLong;
        }
        long answer = Math.min(shortArrival[stairs], longArrival[stairs]);
        return (int) answer;
    }
}
