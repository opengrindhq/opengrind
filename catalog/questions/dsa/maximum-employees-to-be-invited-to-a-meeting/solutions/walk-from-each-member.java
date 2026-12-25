class Solution {
    public int maximumInvitations(int[] favorite) {
        int n = favorite.length;
        // longest[v] is the longest line that ends at v and counts v itself. It stays 0 unless v is in a pair.
        int[] longest = new int[n];
        int bestRing = 0;
        for (int start = 0; start < n; start++) {
            int cur = start;
            Set<Integer> seen = new HashSet<>();
            seen.add(start);
            while (favorite[favorite[cur]] != cur && !seen.contains(favorite[cur])) {
                cur = favorite[cur];
                seen.add(cur);
            }
            int length = seen.size();
            if (favorite[favorite[cur]] == cur) longest[cur] = Math.max(longest[cur], length);
            else if (favorite[cur] == start) bestRing = Math.max(bestRing, length);
        }
        int pairTotal = 0;
        for (int line : longest) pairTotal += line;
        return Math.max(bestRing, pairTotal);
    }
}
