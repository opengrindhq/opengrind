class Solution {
    public String smallestWord(String str1, String str2) {
        int n = str1.length(), m = str2.length();
        int size = n + m - 1;
        char[] word = new char[size];
        Arrays.fill(word, 'a');
        boolean[] fixed = new boolean[size];
        // Every T clue fixes its whole window. Two clues that disagree make the answer impossible.
        for (int i = 0; i < n; i++) {
            if (str1.charAt(i) == 'T') {
                for (int j = 0; j < m; j++) {
                    int p = i + j;
                    if (fixed[p] && word[p] != str2.charAt(j)) return "";
                    word[p] = str2.charAt(j);
                    fixed[p] = true;
                }
            }
        }
        List<Integer> free = new ArrayList<>();
        for (int p = 0; p < size; p++) {
            if (!fixed[p]) free.add(p);
        }
        // Fill the free letters with a's and b's, in dictionary order, until no F window spells str2.
        while (true) {
            String tried = new String(word);
            int broken = 0;
            while (broken < n && (str1.charAt(broken) == 'T' || !tried.startsWith(str2, broken))) broken++;
            if (broken == n) return tried;
            int k = free.size() - 1;
            while (k >= 0 && word[free.get(k)] == 'b') {
                word[free.get(k)] = 'a';
                k--;
            }
            if (k < 0) return "";
            word[free.get(k)] = 'b';
        }
    }
}
