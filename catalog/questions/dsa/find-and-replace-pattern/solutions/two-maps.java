class Solution {
    public List<String> findAndReplacePattern(String[] words, String pattern) {
        List<String> out = new ArrayList<>();
        for (String word : words) {
            char[] forward = new char[26];
            char[] backward = new char[26];
            boolean ok = true;
            for (int i = 0; i < pattern.length() && ok; i++) {
                int p = pattern.charAt(i) - 'a';
                int c = word.charAt(i) - 'a';
                if (forward[p] == 0) forward[p] = word.charAt(i);
                if (backward[c] == 0) backward[c] = pattern.charAt(i);
                if (forward[p] != word.charAt(i) || backward[c] != pattern.charAt(i)) ok = false;
            }
            if (ok) out.add(word);
        }
        return out;
    }
}
