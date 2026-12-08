class Solution {
    public boolean canReach(int[] arr, int start) {
        int n = arr.length;
        boolean[] seen = new boolean[n];
        Deque<Integer> frontier = new ArrayDeque<>();
        seen[start] = true;
        frontier.push(start);
        while (!frontier.isEmpty()) {
            int i = frontier.pop();
            if (arr[i] == 0) return true;
            int[] jumps = {i + arr[i], i - arr[i]};
            for (int j : jumps) {
                if (j >= 0 && j < n && !seen[j]) {
                    seen[j] = true;
                    frontier.push(j);
                }
            }
        }
        return false;
    }
}
