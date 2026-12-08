class Solution {
    public int findJudge(int n, int[][] trust) {
        int[] trustsGiven = new int[n + 1];
        int[] trustsReceived = new int[n + 1];
        for (int[] pair : trust) {
            trustsGiven[pair[0]]++;
            trustsReceived[pair[1]]++;
        }
        for (int person = 1; person <= n; person++) {
            if (trustsGiven[person] == 0 && trustsReceived[person] == n - 1) return person;
        }
        return -1;
    }
}
