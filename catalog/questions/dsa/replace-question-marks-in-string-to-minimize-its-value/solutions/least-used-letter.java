class Solution {
    public String minimizeStringValue(String s) {
        int[] counts = new int[26];
        for (char ch : s.toCharArray()) {
            if (ch != '?') counts[ch - 'a']++;
        }
        List<Character> chosen = new ArrayList<>();
        for (char ch : s.toCharArray()) {
            if (ch != '?') continue;
            // Strict comparison keeps the smallest letter on a tie.
            int letter = 0;
            for (int i = 1; i < 26; i++) {
                if (counts[i] < counts[letter]) letter = i;
            }
            int copies = counts[letter]; // one more of this letter costs `copies`
            counts[letter] = copies + 1;
            char pick = (char) ('a' + letter);
            chosen.add(pick);
        }
        // Sorted picks, placed in order, give the smallest string with these letter counts.
        List<Character> fill = new ArrayList<>(chosen);
        Collections.sort(fill);
        char[] out = s.toCharArray();
        int used = 0;
        for (int i = 0; i < out.length; i++) {
            if (out[i] == '?') out[i] = fill.get(used++);
        }
        return new String(out);
    }
}
