class Solution {
    public int[] removeOrder(int[] parent, int[] rebellious) {
        int n = parent.length;
        int[] par = parent.clone();
        List<Set<Integer>> kids = new ArrayList<>();
        for (int v = 0; v < n; v++) kids.add(new HashSet<>());
        for (int v = 1; v < n; v++) kids.get(par[v]).add(v);
        boolean[] gone = new boolean[n];
        int[] order = new int[n];
        int count = 0;
        while (true) {
            int[] loyalKids = new int[n];
            for (int x = 0; x < n; x++) {
                for (int c : kids.get(x)) {
                    if (rebellious[c] == 0) loyalKids[x]++;
                }
            }
            int pick = -1;
            for (int v = 1; v < n; v++) {
                if (!gone[v] && rebellious[v] == 1 && loyalKids[v] == 0) {
                    pick = v;
                    break;
                }
            }
            if (pick == -1) return Arrays.copyOf(order, count);
            order[count++] = pick;
            gone[pick] = true;
            int up = par[pick];
            Set<Integer> moved = kids.get(pick);
            kids.set(pick, new HashSet<>());
            kids.get(up).remove(pick);
            for (int c : moved) {
                par[c] = up;
                kids.get(up).add(c);
            }
        }
    }
}
