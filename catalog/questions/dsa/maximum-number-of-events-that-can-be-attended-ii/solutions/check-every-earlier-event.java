class Solution {
    public int maxValue(int[][] events, int k) {
        int[][] ordered = Arrays.copyOf(events, events.length);
        Arrays.sort(ordered, (a, b) -> Integer.compare(a[1], b[1]));
        int n = ordered.length;
        long[] prev = new long[n + 1];  // prev[b]: best total from the first b events, with one fewer pick
        for (int count = 1; count <= k; count++) {
            long[] cur = new long[n + 1];
            for (int i = 0; i < n; i++) {
                int start = ordered[i][0], value = ordered[i][2];
                int box = 0;  // box 0 is no events, so this event would stand alone
                for (int j = 0; j < i; j++) {
                    if (ordered[j][1] < start && prev[j + 1] >= prev[box]) {
                        box = j + 1;
                    }
                }
                long earlier = prev[box];  // best total that can come before this event
                long take = value + earlier;
                long skip = cur[i];
                cur[i + 1] = Math.max(take, skip);
            }
            prev = cur;
        }
        return (int) prev[n];
    }
}
