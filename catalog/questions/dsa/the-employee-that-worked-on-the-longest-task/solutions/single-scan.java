class Solution {
    public int hardestWorker(int n, int[][] logs) {
        int previous = 0, bestLength = -1, bestId = -1;
        for (int[] log : logs) {
            int employee = log[0], finish = log[1];
            int length = finish - previous;
            previous = finish;
            if (length > bestLength || (length == bestLength && employee < bestId)) {
                bestLength = length;
                bestId = employee;
            }
        }
        return bestId;
    }
}
