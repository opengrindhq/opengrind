class Solution {
    public long appealSum(String s) {
        int[] lastSeen = new int[26];
        Arrays.fill(lastSeen, -1);
        long endingHere = 0, total = 0;
        for (int i = 0; i < s.length(); i++) {
            int c = s.charAt(i) - 'a';
            int last = lastSeen[c];
            // Only the substrings that start after the last copy gain a new letter.
            int gained = i - last;
            endingHere += gained;
            lastSeen[c] = i;
            total += endingHere;
        }
        return total;
    }
}
