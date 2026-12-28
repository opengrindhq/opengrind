class Solution {
    public int longestExactDistinct(String s, int k) {
        int n = s.length(), best = 0;
        for (int start = 0; start < n; start++) {
            Set<Character> seen = new HashSet<>();
            int shortest = 0;  // letters read until there are k different ones
            while (start + shortest < n && seen.size() < k) {
                seen.add(s.charAt(start + shortest));
                shortest++;
            }
            int longest = shortest;
            if (seen.size() < k) break;  // the string ran out, and it will for every later start too
            for (int end = start + shortest; end < n; end++) {
                seen.add(s.charAt(end));
                if (seen.size() > k) break;  // every longer one holds this letter too
                longest++;
            }
            best = Math.max(best, longest);
        }
        return best;
    }
}
