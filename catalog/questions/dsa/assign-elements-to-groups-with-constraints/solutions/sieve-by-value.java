class Solution {
    public int[] assignElements(int[] groups, int[] elements) {
        int limit = 0;
        for (int g : groups) limit = Math.max(limit, g);
        // inf is one past the last index, so it means "no element"
        int inf = elements.length;
        // first[v]: the smallest index of an element with value v
        int[] first = new int[limit + 1];
        // best[s]: the smallest index of an element that divides group size s
        int[] best = new int[limit + 1];
        Arrays.fill(first, inf);
        Arrays.fill(best, inf);
        for (int j = 0; j < elements.length; j++) {
            int e = elements[j];
            if (e <= limit && first[e] == inf) first[e] = j;
        }
        for (int d = 1; d <= limit; d++) {
            int index = first[d];
            if (index == inf) continue;
            for (int s = d; s <= limit; s += d) best[s] = Math.min(best[s], index);
        }
        int[] out = new int[groups.length];
        for (int i = 0; i < groups.length; i++) {
            out[i] = best[groups[i]] < inf ? best[groups[i]] : -1;
        }
        return out;
    }
}
