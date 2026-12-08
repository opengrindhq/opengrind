class Solution {
    public int maxJumps(int[] arr, int d) {
        int n = arr.length;
        Integer[] order = new Integer[n];
        for (int i = 0; i < n; i++) {
            order[i] = i;
        }
        Arrays.sort(order, (a, b) -> Integer.compare(arr[a], arr[b]));
        int[] best = new int[n];
        Arrays.fill(best, 1);
        int answer = 1;
        for (int i : order) {
            for (int step : new int[]{1, -1}) {
                for (int x = 1; x <= d; x++) {
                    int j = i + step * x;
                    if (j < 0 || j >= n || arr[j] >= arr[i]) {
                        break;
                    }
                    best[i] = Math.max(best[i], 1 + best[j]);
                }
            }
            answer = Math.max(answer, best[i]);
        }
        return answer;
    }
}
