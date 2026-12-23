class Solution {
    public String reorganizeString(String s) {
        int n = s.length();
        int[] counts = new int[26];
        for (char c : s.toCharArray()) {
            counts[c - 'a']++;
        }
        int most = 0;
        for (int c : counts) {
            most = Math.max(most, c);
        }
        int limit = (n + 1) / 2; // one copy for each pair of places, and one for a place left over
        if (most > limit) {
            return "";
        }
        // Letters ordered by how often they appear, most common first.
        Integer[] order = new Integer[26];
        for (int i = 0; i < 26; i++) {
            order[i] = i;
        }
        Arrays.sort(order, (x, y) -> counts[y] - counts[x]);
        char[] out = new char[n];
        int slot = 0;
        // Most common letter first. Places 0, 2, 4, ... are filled before places 1, 3, 5, ...
        for (int letter : order) {
            for (int copy = 0; copy < counts[letter]; copy++) {
                out[slot] = (char) ('a' + letter);
                slot += 2;
                if (slot >= n) {
                    slot = 1;
                }
            }
        }
        return new String(out);
    }
}
