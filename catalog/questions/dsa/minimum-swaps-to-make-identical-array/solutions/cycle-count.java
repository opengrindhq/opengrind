class Solution {
    public int minSwaps(int[] a, int[] b) {
        int n = b.length;
        Map<Integer, Integer> position = new HashMap<>();
        for (int i = 0; i < n; i++) position.put(a[i], i);
        int[] target = new int[n];
        for (int i = 0; i < n; i++) target[i] = position.get(b[i]);
        boolean[] visited = new boolean[n];
        int cycles = 0;
        for (int start = 0; start < n; start++) {
            if (visited[start]) continue;
            cycles++;
            int i = start;
            while (!visited[i]) {
                visited[i] = true;
                i = target[i];
            }
        }
        return n - cycles;
    }
}
