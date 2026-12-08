class Solution {
    public int longestPalindromeLength(String s) {
        int[] firstSeen = new int[1024];
        Arrays.fill(firstSeen, -1);
        firstSeen[0] = 0;
        int mask = 0, best = 0;
        for (int end = 1; end <= s.length(); end++) {
            mask ^= 1 << (s.charAt(end - 1) - '0');
            for (int flip = -1; flip < 10; flip++) {
                int candidate = flip < 0 ? mask : mask ^ (1 << flip);
                if (firstSeen[candidate] >= 0) best = Math.max(best, end - firstSeen[candidate]);
            }
            if (firstSeen[mask] < 0) firstSeen[mask] = end;
        }
        return best;
    }
}
