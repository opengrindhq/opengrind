class Solution {
    public int[] assignElements(int[] groups, int[] elements) {
        int limit = 0;
        for (int g : groups) limit = Math.max(limit, g);
        int inf = elements.length;
        int[] first = new int[limit + 1];
        int[] best = new int[limit + 1];
        Arrays.fill(first, inf);
        Arrays.fill(best, inf);
        for (int j = 0; j < elements.length; j++) {
            int e = elements[j];
            if (e <= limit && first[e] == inf) first[e] = j;
        }
        for (int d = 1; d <= limit; d++) {
            if (first[d] == inf) continue;
            for (int s = d; s <= limit; s += d) best[s] = Math.min(best[s], first[d]);
        }
        int[] out = new int[groups.length];
        for (int i = 0; i < groups.length; i++) {
            out[i] = best[groups[i]] < inf ? best[groups[i]] : -1;
        }
        return out;
    }
}
