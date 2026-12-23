class Solution {
    public int countDistinctSubstrings(String s) {
        HashSet<String> seen = new HashSet<>();
        int n = s.length();
        for (int start = 0; start < n; start++) {
            for (int end = start + 1; end <= n; end++) {
                String text = s.substring(start, end);
                seen.add(text);
            }
        }
        return seen.size() + 1; // the empty substring
    }
}
