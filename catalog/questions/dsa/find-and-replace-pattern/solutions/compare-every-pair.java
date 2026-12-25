class Solution {
    public List<String> findAndReplacePattern(String[] words, String pattern) {
        List<String> out = new ArrayList<>();
        int n = pattern.length();
        for (String word : words) {
            boolean ok = true;
            for (int i = 0; i < n && ok; i++) {
                for (int j = i + 1; j < n && ok; j++) {
                    boolean sameInPattern = pattern.charAt(i) == pattern.charAt(j);
                    boolean sameInWord = word.charAt(i) == word.charAt(j);
                    if (sameInPattern != sameInWord) ok = false;
                }
            }
            if (ok) out.add(word);
        }
        return out;
    }
}
