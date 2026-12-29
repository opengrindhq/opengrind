class Solution {
    public List<String> palindromicSubstrings(String s) {
        Set<String> found = new HashSet<>();
        int n = s.length();
        // An even center number sits on a letter; an odd one sits in the gap between two letters.
        for (int center = 0; center < 2 * n - 1; center++) {
            int left = center / 2;
            int right = left + center % 2;
            int lo = left, hi = right;
            while (lo >= 0 && hi < n && s.charAt(lo) == s.charAt(hi)) {
                found.add(s.substring(lo, hi + 1));
                lo--;
                hi++;
            }
        }
        List<String> result = new ArrayList<>(found);
        Collections.sort(result);
        return result;
    }
}
