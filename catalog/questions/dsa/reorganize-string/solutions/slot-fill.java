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
        if (most > (n + 1) / 2) {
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
        for (int letter : order) {
            for (int t = 0; t < counts[letter]; t++) {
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
