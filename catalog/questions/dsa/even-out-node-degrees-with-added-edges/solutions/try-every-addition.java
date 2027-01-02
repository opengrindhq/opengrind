class Solution {
    public boolean isPossible(int n, int[][] edges) {
        List<Set<Integer>> adj = new ArrayList<>();
        for (int v = 0; v <= n; v++) {
            adj.add(new HashSet<>());
        }
        for (int[] e : edges) {
            adj.get(e[0]).add(e[1]);
            adj.get(e[1]).add(e[0]);
        }
        List<Integer> odd = new ArrayList<>();
        for (int v = 1; v <= n; v++) {
            if (adj.get(v).size() % 2 == 1) {
                odd.add(v);
            }
        }
        if (odd.isEmpty()) {
            return true;
        }
        List<int[]> missing = new ArrayList<>();
        for (int a = 1; a <= n; a++) {
            for (int b = a + 1; b <= n; b++) {
                if (!adj.get(a).contains(b)) {
                    missing.add(new int[] {a, b});
                }
            }
        }
        for (int i = 0; i < missing.size(); i++) {
            // When j is i, only one edge is added.
            for (int j = i; j < missing.size(); j++) {
                List<int[]> added = new ArrayList<>();
                added.add(missing.get(i));
                if (j != i) {
                    added.add(missing.get(j));
                }
                Set<Integer> left = new HashSet<>(odd);
                for (int[] newEdge : added) {
                    for (int end : newEdge) {
                        // A new edge flips each of its ends between odd and even.
                        if (left.contains(end)) {
                            left.remove(end);
                        } else {
                            left.add(end);
                        }
                    }
                }
                if (left.isEmpty()) {
                    return true;
                }
            }
        }
        return false;
    }
}
