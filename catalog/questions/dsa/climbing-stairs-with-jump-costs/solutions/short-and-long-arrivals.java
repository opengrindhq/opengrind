class Solution {
    public int minClimbCost(int stairs, int costOne, int costTwo, int costThree) {
        long inf = 1L << 60;
        long[] shortArrival = new long[stairs + 1];
        long[] longArrival = new long[stairs + 1];
        Arrays.fill(longArrival, inf);
        shortArrival[0] = 0;
        for (int i = 1; i <= stairs; i++) {
            shortArrival[i] = Math.min(shortArrival[i - 1], longArrival[i - 1]) + costOne;
            if (i >= 2) longArrival[i] = Math.min(longArrival[i], shortArrival[i - 2] + costTwo);
            if (i >= 3) longArrival[i] = Math.min(longArrival[i], shortArrival[i - 3] + costThree);
        }
        return (int) Math.min(shortArrival[stairs], longArrival[stairs]);
    }
}
