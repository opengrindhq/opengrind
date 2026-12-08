class Solution {
    public int minSwaps(int[] arr) {
        int n = arr.length;
        int[] order = new int[n];
        int m = 0;
        Deque<Integer> stack = new ArrayDeque<>();
        int cur = 0;
        while (cur < n || !stack.isEmpty()) {
            while (cur < n) {
                stack.push(cur);
                cur = 2 * cur + 1;
            }
            cur = stack.pop();
            order[m++] = cur;
            cur = 2 * cur + 2;
        }
        int[] sorted = arr.clone();
        Arrays.sort(sorted);
        Map<Integer, Integer> rank = new HashMap<>();
        for (int k = 0; k < n; k++) rank.put(sorted[k], k);
        int[] perm = new int[n];
        for (int i = 0; i < n; i++) perm[i] = order[rank.get(arr[i])];
        boolean[] seen = new boolean[n];
        int cycles = 0;
        for (int i = 0; i < n; i++) {
            if (!seen[i]) {
                cycles++;
                int j = i;
                while (!seen[j]) {
                    seen[j] = true;
                    j = perm[j];
                }
            }
        }
        return n - cycles;
    }
}
