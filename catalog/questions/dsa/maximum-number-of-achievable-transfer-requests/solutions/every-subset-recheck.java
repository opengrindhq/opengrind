class Solution {
    public int maximumRequests(int n, int[][] requests) {
        int m = requests.length;
        int best = 0;
        for (int mask = 0; mask < (1 << m); mask++) { // each bit of mask says whether one request is granted
            int[] balance = new int[n]; // employees arriving minus employees leaving, per building
            int granted = 0;
            for (int i = 0; i < m; i++) {
                if ((mask >> i & 1) == 1) {
                    int origin = requests[i][0], target = requests[i][1];
                    balance[origin]--;
                    balance[target]++;
                    granted++;
                }
            }
            boolean even = true; // every building is back at zero
            for (int change : balance) {
                if (change != 0) even = false;
            }
            if (even) {
                best = Math.max(best, granted);
            }
        }
        return best;
    }
}
