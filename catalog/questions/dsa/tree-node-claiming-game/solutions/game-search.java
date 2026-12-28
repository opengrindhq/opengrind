class Solution {
    public boolean canWin(int n, int[][] edges, int start) {
        int[] adj = new int[n]; // bit b of adj[a] is on when a and b are joined
        for (int[] e : edges) {
            adj[e[0]] |= 1 << e[1];
            adj[e[1]] |= 1 << e[0];
        }
        int full = (1 << n) - 1;
        Map<Integer, Integer> memo = new HashMap<>();
        List<Integer> openings = new ArrayList<>(); // the final lead after each first claim
        for (int first = 0; first < n; first++) {
            if (first != start) {
                openings.add(finalLead(adj, n, full, 1 << first, 1 << start, 1, false, memo));
            }
        }
        int best = Collections.max(openings);
        return best > 0;
    }

    // The first player's nodes minus the second player's at the end, when both play their best from here.
    private int finalLead(int[] adj, int n, int full, int mine, int theirs, int turn, boolean passed, Map<Integer, Integer> memo) {
        int key = mine | (theirs << 10) | (turn << 20) | ((passed ? 1 : 0) << 21);
        Integer found = memo.get(key);
        if (found != null) return found;
        int unclaimed = full & ~(mine | theirs);
        int own = turn == 0 ? mine : theirs;
        int reach = 0;
        for (int i = 0; i < n; i++) {
            if (((own >> i) & 1) != 0) reach |= adj[i];
        }
        int claims = reach & unclaimed;
        int lead;
        if (unclaimed == 0 || (claims == 0 && passed)) {
            int mineCount = Integer.bitCount(mine);
            int theirsCount = Integer.bitCount(theirs);
            lead = mineCount - theirsCount;
        } else if (claims == 0) {
            lead = finalLead(adj, n, full, mine, theirs, 1 - turn, true, memo);
        } else {
            List<Integer> leads = new ArrayList<>();
            for (int i = 0; i < n; i++) {
                if (((claims >> i) & 1) == 0) continue;
                if (turn == 0) leads.add(finalLead(adj, n, full, mine | (1 << i), theirs, 1, false, memo));
                else leads.add(finalLead(adj, n, full, mine, theirs | (1 << i), 0, false, memo));
            }
            lead = turn == 0 ? Collections.max(leads) : Collections.min(leads);
        }
        memo.put(key, lead);
        return lead;
    }
}
