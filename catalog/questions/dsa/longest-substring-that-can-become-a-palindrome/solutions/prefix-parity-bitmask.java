class Solution {
    public int longestPalindromeLength(String s) {
        int[] firstSeen = new int[1024]; // after how many digits each set of odd digits first came up
        Arrays.fill(firstSeen, -1);
        firstSeen[0] = 0;
        int mask = 0; // one bit per digit: 1 when its count so far is odd
        int best = 0;
        for (int end = 1; end <= s.length(); end++) {
            mask ^= 1 << (s.charAt(end - 1) - '0');
            int start = end;
            for (int flip = -1; flip < 10; flip++) {
                int candidate = flip < 0 ? mask : mask ^ (1 << flip);
                if (firstSeen[candidate] >= 0) start = Math.min(start, firstSeen[candidate]);
            }
            int length = end - start;
            best = Math.max(best, length);
            if (firstSeen[mask] < 0) firstSeen[mask] = end;
        }
        return best;
    }
}
