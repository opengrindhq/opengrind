class Solution {
    public int partitionString(String s) {
        int pieces = 1;
        boolean[] seen = new boolean[26];
        for (int i = 0; i < s.length(); i++) {
            int k = s.charAt(i) - 'a';
            if (seen[k]) {
                // The letter that repeats opens the next piece, so it goes into the new set.
                pieces++;
                Arrays.fill(seen, false);
            }
            seen[k] = true;
        }
        return pieces;
    }
}
