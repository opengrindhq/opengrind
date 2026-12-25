class Solution {
    public int maxLengthBetweenEqualCharacters(String s) {
        int best = -1;
        for (int i = 0; i < s.length(); i++) {
            for (int j = i + 1; j < s.length(); j++) {
                if (s.charAt(i) == s.charAt(j)) {
                    int gap = j - i - 1;
                    best = Math.max(best, gap);
                }
            }
        }
        return best;
    }
}
