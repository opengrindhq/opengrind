class Solution {
    public int[] countServers(int n, int[][] logs, int x, int[] queries) {
        int[][] byTime = logs.clone();
        Arrays.sort(byTime, (a, b) -> Integer.compare(a[1], b[1]));
        int count = queries.length;
        Integer[] order = new Integer[count];
        for (int i = 0; i < count; i++) order[i] = i;
        Arrays.sort(order, (a, b) -> Integer.compare(queries[a], queries[b]));
        int[] hits = new int[n + 1];  // requests from each server inside the current window
        int active = 0;               // servers with at least one request inside the window
        int added = 0, removed = 0;
        int[] answer = new int[count];
        for (int i : order) {
            int q = queries[i];
            int start = q - x;
            while (added < byTime.length && byTime[added][1] <= q) {
                int server = byTime[added][0];
                if (hits[server] == 0) active++;
                hits[server]++;
                added++;
            }
            while (removed < added && byTime[removed][1] < start) {
                int server = byTime[removed][0];
                hits[server]--;
                if (hits[server] == 0) active--;
                removed++;
            }
            answer[i] = n - active;
        }
        return answer;
    }
}
