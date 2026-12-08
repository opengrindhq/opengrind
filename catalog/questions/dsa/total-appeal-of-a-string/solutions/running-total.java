class Solution {
    public long appealSum(String s) {
        int[] lastSeen = new int[26];
        Arrays.fill(lastSeen, -1);
        long endingHere = 0, total = 0;
        for (int i = 0; i < s.length(); i++) {
            int c = s.charAt(i) - 'a';
            // Substrings that start after the last copy of this letter gain it as a new distinct letter.
            endingHere += i - lastSeen[c];
            lastSeen[c] = i;
            total += endingHere;
        }
        return total;
    }
}
