class Solution {
    public int findTheLongestSubstring(String s) {
        int[] firstSeen = new int[32]; // state -> the shortest prefix that has it
        Arrays.fill(firstSeen, -1);
        firstSeen[0] = 0; // the empty prefix has state 0
        int state = 0; // one bit per vowel: 1 when its count so far is odd
        int best = 0;
        for (int position = 1; position <= s.length(); position++) {
            state ^= bitOf(s.charAt(position - 1));
            if (firstSeen[state] >= 0) {
                int before = firstSeen[state];
                int length = position - before;
                best = Math.max(best, length);
            } else {
                firstSeen[state] = position; // only the first, never a later one
            }
        }
        return best;
    }

    // A consonant has no bit, so it changes nothing.
    private int bitOf(char letter) {
        return letter == 'a' ? 1 : letter == 'e' ? 2 : letter == 'i' ? 4 : letter == 'o' ? 8 : letter == 'u' ? 16 : 0;
    }
}
