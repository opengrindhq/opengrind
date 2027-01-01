class Solution {
    public long countMatchingTriplets(String s) {
        int n = s.length();
        List<Map<Integer, int[]>> rightGroups = groupRightPieces(s);
        long total = 0;
        int[] none = {0, 0};
        int[] last = new int[26]; // each letter's nearest position before m
        Arrays.fill(last, -1);
        for (int m = 1; m < n; m++) {
            last[s.charAt(m - 1) - 'a'] = m - 1;
            int[] positions = seen(last);
            int mask = 0;
            for (int t = positions.length - 1; t >= 0; t--) {
                int pos = positions[t];
                mask |= 1 << (s.charAt(pos) - 'a');
                int before = t > 0 ? positions[t - 1] : -1;
                long starts = pos - before;
                int[] group = rightGroups.get(m).getOrDefault(mask, none);
                long ends = group[1];
                long triples = starts * ends;
                total += triples;
            }
        }
        return total;
    }

    private List<Map<Integer, int[]>> groupRightPieces(String s) {
        int n = s.length();
        // rightGroups.get(m): for right pieces starting at m, each set of letters maps to the first
        // end that gives it and to how many ends give it.
        List<Map<Integer, int[]>> rightGroups = new ArrayList<>();
        for (int m = 0; m < n; m++) {
            rightGroups.add(new HashMap<>());
        }
        int[] first = new int[26]; // each letter's nearest position at or after m
        Arrays.fill(first, -1);
        for (int m = n - 1; m >= 1; m--) {
            first[s.charAt(m) - 'a'] = m;
            int[] positions = seen(first);
            int mask = 0;
            for (int t = 0; t < positions.length; t++) {
                int pos = positions[t];
                mask |= 1 << (s.charAt(pos) - 'a');
                int after = t + 1 < positions.length ? positions[t + 1] : n;
                int size = after - pos;
                rightGroups.get(m).put(mask, new int[] {pos, size});
            }
        }
        return rightGroups;
    }

    // The positions of the letters seen so far, in increasing order.
    private int[] seen(int[] nearest) {
        return Arrays.stream(nearest).filter(p -> p >= 0).sorted().toArray();
    }
}
