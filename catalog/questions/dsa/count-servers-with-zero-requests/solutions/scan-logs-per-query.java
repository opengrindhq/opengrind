class Solution {
    public int[] countServers(int n, int[][] logs, int x, int[] queries) {
        int[] answer = new int[queries.length];
        for (int i = 0; i < queries.length; i++) {
            int q = queries[i];
            int start = q - x;
            Set<Integer> busy = new HashSet<>();  // servers with at least one request inside the window
            for (int[] log : logs) {
                int server = log[0], time = log[1];
                if (start <= time && time <= q) busy.add(server);
            }
            answer[i] = n - busy.size();
        }
        return answer;
    }
}
