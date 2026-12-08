class Solution {
    public int[] remainingMethods(int n, int k, int[][] invocations) {
        List<List<Integer>> callees = new ArrayList<>();
        for (int i = 0; i < n; i++) callees.add(new ArrayList<>());
        for (int[] call : invocations) callees.get(call[0]).add(call[1]);
        boolean[] suspicious = new boolean[n];
        suspicious[k] = true;
        Deque<Integer> pending = new ArrayDeque<>();
        pending.push(k);
        while (!pending.isEmpty()) {
            int method = pending.pop();
            for (int callee : callees.get(method)) {
                if (!suspicious[callee]) {
                    suspicious[callee] = true;
                    pending.push(callee);
                }
            }
        }
        for (int[] call : invocations) {
            if (suspicious[call[1]] && !suspicious[call[0]]) {
                int[] all = new int[n];
                for (int i = 0; i < n; i++) all[i] = i;
                return all;
            }
        }
        int count = 0;
        for (boolean s : suspicious) {
            if (!s) count++;
        }
        int[] rest = new int[count];
        int idx = 0;
        for (int m = 0; m < n; m++) {
            if (!suspicious[m]) rest[idx++] = m;
        }
        return rest;
    }
}
