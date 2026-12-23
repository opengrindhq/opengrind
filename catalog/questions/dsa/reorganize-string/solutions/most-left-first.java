class Solution {
    public String reorganizeString(String s) {
        int[] counts = new int[26]; // how many copies of each letter are left
        for (char c : s.toCharArray()) {
            counts[c - 'a']++;
        }
        StringBuilder out = new StringBuilder();
        while (out.length() < s.length()) {
            int last = out.length() == 0 ? -1 : out.charAt(out.length() - 1) - 'a';
            int best = -1;
            for (int letter = 0; letter < 26; letter++) {
                if (letter == last || counts[letter] == 0) {
                    continue;
                }
                if (best == -1 || counts[letter] > counts[best]) {
                    best = letter;
                }
            }
            if (best == -1) {
                return ""; // only copies of the last letter are left
            }
            out.append((char) ('a' + best));
            counts[best]--;
        }
        return out.toString();
    }
}
