class Solution {
    public boolean wordBreak(String s, String[] wordDict) {
        Set<String> words = new HashSet<>(Arrays.asList(wordDict));
        int longest = 0;  // no piece longer than this can be a word
        for (String word : wordDict) {
            longest = Math.max(longest, word.length());
        }
        boolean[] can = new boolean[s.length() + 1];  // can[i]: the first i letters can be cut into words
        can[0] = true;  // no letters at all need no cut
        for (int end = 1; end <= s.length(); end++) {
            for (int length = 1; length <= Math.min(longest, end); length++) {
                int start = end - length;  // the last piece is s[start:end]
                String piece = s.substring(start, end);
                if (can[start] && words.contains(piece)) {
                    can[end] = true;
                    break;
                }
            }
        }
        return can[s.length()];
    }
}
