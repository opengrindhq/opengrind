class Solution {
    public int minExtraChar(String s, String[] dictionary) {
        Set<String> words = new HashSet<>(Arrays.asList(dictionary));
        return fewestFrom(s, words, 0);
    }

    // The fewest extra letters from position i to the end, trying every choice, with no saved answers.
    private int fewestFrom(String s, Set<String> words, int i) {
        if (i == s.length()) {
            return 0;
        }
        int rest = fewestFrom(s, words, i + 1);  // leave this one letter over
        int leave = rest + 1;
        int result = leave;
        for (int end = i + 1; end <= s.length(); end++) {
            String piece = s.substring(i, end);  // or take a word that starts here
            if (words.contains(piece)) {
                int take = fewestFrom(s, words, end);
                result = Math.min(result, take);
            }
        }
        return result;
    }
}
