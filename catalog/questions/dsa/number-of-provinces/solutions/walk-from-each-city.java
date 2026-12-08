class Solution {
    public int findCircleNum(int[][] isConnected) {
        int n = isConnected.length;
        boolean[] seen = new boolean[n];
        int provinces = 0;
        for (int city = 0; city < n; city++) {
            if (seen[city]) continue;
            provinces++;
            seen[city] = true;
            Deque<Integer> stack = new ArrayDeque<>();
            stack.push(city);
            while (!stack.isEmpty()) {
                int current = stack.pop();
                for (int nxt = 0; nxt < n; nxt++) {
                    if (isConnected[current][nxt] == 1 && !seen[nxt]) {
                        seen[nxt] = true;
                        stack.push(nxt);
                    }
                }
            }
        }
        return provinces;
    }
}
