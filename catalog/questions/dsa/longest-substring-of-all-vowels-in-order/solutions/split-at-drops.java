class Solution {
    public int longestBeautifulSubstring(String word) {
        int n = word.length(), best = 0, start = 0;
        for (int end = 1; end <= n; end++) {
            char before = word.charAt(end - 1);
            if (end == n || word.charAt(end) < before) {
                // The letters from start to end - 1 never go backwards, so only the five vowels are left to check.
                int length = end - start;
                Set<Character> found = new HashSet<>();
                for (int i = start; i < end; i++) found.add(word.charAt(i));
                int vowels = found.size();
                if (vowels == 5) best = Math.max(best, length);
                start = end;
            }
        }
        return best;
    }
}
