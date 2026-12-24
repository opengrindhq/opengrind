class Solution {
    public boolean canReach(int[] arr, int start) {
        int n = arr.length;
        boolean[] seen = new boolean[n];
        Deque<Integer> frontier = new ArrayDeque<>();
        seen[start] = true;
        frontier.push(start);
        while (!frontier.isEmpty()) {
            int i = frontier.pop();
            int right = i + arr[i];
            int left = i - arr[i];
            if (arr[i] == 0) return true;
            for (int j : new int[]{right, left}) {
                if (j >= 0 && j < n && !seen[j]) {
                    seen[j] = true;
                    frontier.push(j);
                }
            }
        }
        return false;
    }
}
