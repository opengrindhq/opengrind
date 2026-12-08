class Solution {
    public int findTheLongestSubstring(String s) {
        int[] firstSeen = new int[32];
        Arrays.fill(firstSeen, -1);
        firstSeen[0] = 0;
        int state = 0, best = 0;
        for (int position = 1; position <= s.length(); position++) {
            char c = s.charAt(position - 1);
            int bit = c == 'a' ? 1 : c == 'e' ? 2 : c == 'i' ? 4 : c == 'o' ? 8 : c == 'u' ? 16 : 0;
            state ^= bit;
            if (firstSeen[state] >= 0) {
                best = Math.max(best, position - firstSeen[state]);
            } else {
                firstSeen[state] = position;
            }
        }
        return best;
    }
}
