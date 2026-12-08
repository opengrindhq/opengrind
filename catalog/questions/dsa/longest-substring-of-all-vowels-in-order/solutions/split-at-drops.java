class Solution {
    public int longestBeautifulSubstring(String word) {
        int n = word.length(), best = 0, start = 0;
        for (int end = 1; end <= n; end++) {
            if (end == n || word.charAt(end) < word.charAt(end - 1)) {
                Set<Character> letters = new HashSet<>();
                for (int i = start; i < end; i++) letters.add(word.charAt(i));
                if (letters.size() == 5) best = Math.max(best, end - start);
                start = end;
            }
        }
        return best;
    }
}
