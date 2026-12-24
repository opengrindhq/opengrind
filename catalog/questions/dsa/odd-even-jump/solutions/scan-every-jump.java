class Solution {
    // Look at every later index and keep the best destination for this kind of jump. -1 means no jump.
    private int nextIndex(int[] arr, int i, boolean odd) {
        int best = -1;
        for (int j = i + 1; j < arr.length; j++) {
            if (odd) {
                if (arr[j] >= arr[i] && (best < 0 || arr[j] < arr[best])) best = j;
            } else if (arr[j] <= arr[i] && (best < 0 || arr[j] > arr[best])) {
                best = j;
            }
        }
        return best;
    }

    public int oddEvenJumps(int[] arr) {
        int n = arr.length;
        int good = 0;
        for (int start = 0; start < n; start++) {
            // A state is {index, 1 if the next jump is odd and 0 if it is even}.
            boolean[][] seen = new boolean[n][2];
            seen[start][1] = true;
            Deque<int[]> queue = new ArrayDeque<>();
            queue.add(new int[] {start, 1});
            boolean reached = false;
            while (!queue.isEmpty()) {
                int[] state = queue.poll();
                int i = state[0], odd = state[1];
                if (i == n - 1) {
                    reached = true;
                    break;
                }
                int j = nextIndex(arr, i, odd == 1);
                if (j >= 0 && !seen[j][1 - odd]) {
                    seen[j][1 - odd] = true;
                    queue.add(new int[] {j, 1 - odd});
                }
            }
            if (reached) good++;
        }
        return good;
    }
}
