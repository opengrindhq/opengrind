class Solution {
    private boolean matches(String word, String pattern) {
        int n = pattern.length();
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                boolean sameInPattern = pattern.charAt(i) == pattern.charAt(j);
                boolean sameInWord = word.charAt(i) == word.charAt(j);
                if (sameInPattern != sameInWord) return false;
            }
        }
        return true;
    }

    public List<String> findAndReplacePattern(String[] words, String pattern) {
        List<String> out = new ArrayList<>();
        for (String word : words) {
            if (matches(word, pattern)) out.add(word);
        }
        return out;
    }
}
