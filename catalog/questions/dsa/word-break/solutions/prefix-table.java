class Solution {
    public boolean wordBreak(String s, String[] wordDict) {
        Set<String> words = new HashSet<>(Arrays.asList(wordDict));
        int longest = 0;
        for (String word : wordDict) {
            longest = Math.max(longest, word.length());
        }
        boolean[] can = new boolean[s.length() + 1];
        can[0] = true;
        for (int end = 1; end <= s.length(); end++) {
            for (int length = 1; length <= Math.min(longest, end); length++) {
                if (can[end - length] && words.contains(s.substring(end - length, end))) {
                    can[end] = true;
                    break;
                }
            }
        }
        return can[s.length()];
    }
}
