class Solution {
    private boolean extend(String[] words, boolean[] used, String word, int placed) {
        char last = word.charAt(word.length() - 1);
        if (placed == words.length)
            return last == words[0].charAt(0);  // the line must join back to its start
        for (int i = 0; i < words.length; i++) {
            String following = words[i];
            if (!used[i] && following.charAt(0) == last) {
                used[i] = true;
                if (extend(words, used, following, placed + 1)) return true;
                used[i] = false;
            }
        }
        return false;
    }

    public boolean canFormCircle(String[] words) {
        boolean[] used = new boolean[words.length];
        used[0] = true;
        return extend(words, used, words[0], 1);
    }
}
