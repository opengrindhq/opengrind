class Solution {
    public int canCompleteCircuit(int[] gas, int[] cost) {
        int n = gas.length;
        for (int start = 0; start < n; start++) {
            int tank = 0;
            boolean finished = true;
            for (int k = 0; k < n; k++) {
                int i = (start + k) % n;
                tank += gas[i] - cost[i];
                if (tank < 0) {
                    finished = false;
                    break;
                }
            }
            if (finished) return start;
        }
        return -1;
    }
}
