class Solution {
    // start -> can the letters from start to the end be cut? False answers are kept too
    private final Map<Integer, Boolean> known = new HashMap<>();

    public boolean wordBreak(String s, String[] wordDict) {
        known.clear();
        return canSplit(s, wordDict, 0);
    }

    private boolean canSplit(String s, String[] wordDict, int start) {
        if (start == s.length()) {
            return true;  // nothing is left: the cut is finished
        }
        if (!known.containsKey(start)) {
            boolean found = false;
            for (String word : wordDict) {
                if (s.startsWith(word, start) && canSplit(s, wordDict, start + word.length())) {
                    found = true;
                    break;
                }
            }
            known.put(start, found);
        }
        return known.get(start);
    }
}
