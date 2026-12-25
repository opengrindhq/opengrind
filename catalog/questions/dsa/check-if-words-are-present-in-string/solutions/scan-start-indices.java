class Solution {
    public boolean[] wordsPresent(String s, String[] words) {
        boolean[] result = new boolean[words.length];
        for (int i = 0; i < words.length; i++) {
            String word = words[i];
            boolean found = false;
            for (int start = 0; start + word.length() <= s.length(); start++) {
                if (s.startsWith(word, start)) {
                    found = true;
                    break;
                }
            }
            result[i] = found;
        }
        return result;
    }
}
