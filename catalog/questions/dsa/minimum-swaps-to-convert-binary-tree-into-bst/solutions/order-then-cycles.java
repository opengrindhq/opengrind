class Solution {
    public int minSwaps(int[] arr) {
        int n = arr.length;
        // Read the slots left side, node, right side: a search tree's values rise in this order.
        List<Integer> order = new ArrayList<>();
        Deque<Integer> stack = new ArrayDeque<>();
        int cur = 0;
        while (cur < n || !stack.isEmpty()) {
            while (cur < n) {
                stack.push(cur);
                cur = 2 * cur + 1;
            }
            int node = stack.pop();
            order.add(node);
            cur = 2 * node + 2;
        }
        int[] values = arr.clone();
        Arrays.sort(values);
        Map<Integer, Integer> rank = new HashMap<>();
        for (int k = 0; k < n; k++) rank.put(values[k], k);
        // perm[i] is the slot where the value now in slot i belongs.
        int[] perm = new int[n];
        for (int i = 0; i < n; i++) {
            int place = rank.get(arr[i]);
            int target = order.get(place);
            perm[i] = target;
        }
        boolean[] seen = new boolean[n];
        int cycles = 0;
        for (int start = 0; start < n; start++) {
            if (!seen[start]) {
                cycles++;
                int nxt = start;
                while (!seen[nxt]) {
                    int slot = nxt;
                    seen[slot] = true;
                    nxt = perm[slot];
                }
            }
        }
        // A loop of k slots takes k - 1 swaps, so each loop saves one.
        return n - cycles;
    }
}
