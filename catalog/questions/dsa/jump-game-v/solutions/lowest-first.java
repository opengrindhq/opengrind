class Solution {
    public int maxJumps(int[] arr, int d) {
        int n = arr.length;
        Integer[] order = new Integer[n];
        for (int i = 0; i < n; i++) {
            order[i] = i;
        }
        Arrays.sort(order, (a, b) -> Integer.compare(arr[a], arr[b]));
        int[] best = new int[n];
        int answer = 0;
        for (int i : order) {
            int first = Math.max(0, i - d);
            int last = Math.min(n - 1, i + d);
            List<Integer> landings = new ArrayList<>();
            for (int j = i + 1; j <= last && arr[j] < arr[i]; j++) {
                landings.add(j);
            }
            for (int j = i - 1; j >= first && arr[j] < arr[i]; j--) {
                landings.add(j);
            }
            int longest = 0;
            for (int spot : landings) {
                longest = Math.max(longest, best[spot]);
            }
            best[i] = 1 + longest;
            answer = Math.max(answer, best[i]);
        }
        return answer;
    }
}
