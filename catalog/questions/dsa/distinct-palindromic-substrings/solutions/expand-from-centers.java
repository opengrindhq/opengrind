class Solution {
    public List<String> palindromicSubstrings(String s) {
        Set<String> found = new HashSet<>();
        int n = s.length();
        for (int center = 0; center < 2 * n - 1; center++) {
            int left = center / 2;
            int right = left + center % 2;
            while (left >= 0 && right < n && s.charAt(left) == s.charAt(right)) {
                found.add(s.substring(left, right + 1));
                left--;
                right++;
            }
        }
        List<String> result = new ArrayList<>(found);
        Collections.sort(result);
        return result;
    }
}
