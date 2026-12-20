class Solution {
    public boolean wordBreak(String s, String[] wordDict) {
        return canSplit(s, wordDict, 0);
    }

    // Can the letters from start to the end be cut into words?
    private boolean canSplit(String s, String[] wordDict, int start) {
        if (start == s.length()) {
            return true;  // nothing is left: the cut is finished
        }
        for (String word : wordDict) {
            if (s.startsWith(word, start) && canSplit(s, wordDict, start + word.length())) {
                return true;
            }
        }
        return false;
    }
}
