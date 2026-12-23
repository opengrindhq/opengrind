class Solution {
    public int numberOfSubstrings(String s) {
        int total = 0;
        int n = s.length();
        for (int start = 0; start < n; start++) {
            Set<Character> seen = new HashSet<>();
            int found = 0;
            for (int end = start; end < n; end++) {
                seen.add(s.charAt(end));
                if (seen.size() == 3) {
                    found++;
                }
            }
            total += found;
        }
        return total;
    }
}
