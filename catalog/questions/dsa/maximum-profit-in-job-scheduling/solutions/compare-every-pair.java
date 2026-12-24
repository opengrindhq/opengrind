class Solution {
    public int jobScheduling(int[] startTime, int[] endTime, int[] profit) {
        int n = startTime.length;
        Integer[] order = new Integer[n];
        for (int i = 0; i < n; i++) order[i] = i;
        Arrays.sort(order, (a, b) -> Integer.compare(endTime[a], endTime[b]));

        int[] chain = new int[n];  // chain[i]: most profit when job i is the last one taken
        int most = 0;
        for (int i = 0; i < n; i++) {
            int start = startTime[order[i]], gain = profit[order[i]];
            int before = 0;  // the best total among the jobs that end by this start
            for (int j = 0; j < i; j++) {
                if (endTime[order[j]] <= start) before = Math.max(before, chain[j]);
            }
            chain[i] = before + gain;
            most = Math.max(most, chain[i]);
        }
        return most;
    }
}
