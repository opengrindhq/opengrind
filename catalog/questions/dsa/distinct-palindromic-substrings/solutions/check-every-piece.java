class Solution {
    public List<String> palindromicSubstrings(String s) {
        Set<String> found = new HashSet<>();
        int n = s.length();
        for (int start = 0; start < n; start++) {
            for (int end = start; end < n; end++) {
                String piece = s.substring(start, end + 1);
                int lo = start, hi = end;
                while (lo < hi && s.charAt(lo) == s.charAt(hi)) {
                    lo++;
                    hi--;
                }
                if (lo >= hi) found.add(piece);
            }
        }
        List<String> result = new ArrayList<>(found);
        Collections.sort(result);
        return result;
    }
}
