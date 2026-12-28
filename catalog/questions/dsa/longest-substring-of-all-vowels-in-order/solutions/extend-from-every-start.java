class Solution {
    public int longestBeautifulSubstring(String word) {
        int n = word.length(), best = 0;
        for (int start = 0; start < n; start++) {
            Set<Character> found = new HashSet<>();
            for (int end = start; end < n; end++) {
                if (end > start && word.charAt(end) < word.charAt(end - 1)) break;  // the letters went backwards
                found.add(word.charAt(end));
                int length = end - start + 1;
                if (found.size() == 5) best = Math.max(best, length);
            }
        }
        return best;
    }
}
