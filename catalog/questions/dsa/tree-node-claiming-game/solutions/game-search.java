class Solution {
    public boolean canWin(int n, int[][] edges, int start) {
        int[] adj = new int[n];
        for (int[] e : edges) {
            adj[e[0]] |= 1 << e[1];
            adj[e[1]] |= 1 << e[0];
        }
        int full = (1 << n) - 1;
        Map<Integer, Integer> memo = new HashMap<>();
        int best = -1000;
        for (int v = 0; v < n; v++) {
            if (v == start) continue;
            best = Math.max(best, value(adj, n, full, 1 << v, 1 << start, 1, false, memo));
        }
        return best > 0;
    }

    private int value(int[] adj, int n, int full, int mine, int theirs, int turn, boolean passed, Map<Integer, Integer> memo) {
        int key = mine | (theirs << 10) | (turn << 20) | ((passed ? 1 : 0) << 21);
        Integer found = memo.get(key);
        if (found != null) return found;
        int freeNodes = full & ~(mine | theirs);
        int own = turn == 0 ? mine : theirs;
        int reach = 0;
        for (int i = 0; i < n; i++) {
            if (((own >> i) & 1) != 0) reach |= adj[i];
        }
        int moves = reach & freeNodes;
        int result;
        if (freeNodes == 0 || (moves == 0 && passed)) {
            result = Integer.bitCount(mine) - Integer.bitCount(theirs);
        } else if (moves == 0) {
            result = value(adj, n, full, mine, theirs, 1 - turn, true, memo);
        } else {
            result = turn == 0 ? -1000 : 1000;
            for (int i = 0; i < n; i++) {
                if (((moves >> i) & 1) == 0) continue;
                int v = turn == 0
                    ? value(adj, n, full, mine | (1 << i), theirs, 1, false, memo)
                    : value(adj, n, full, mine, theirs | (1 << i), 0, false, memo);
                result = turn == 0 ? Math.max(result, v) : Math.min(result, v);
            }
        }
        memo.put(key, result);
        return result;
    }
}
