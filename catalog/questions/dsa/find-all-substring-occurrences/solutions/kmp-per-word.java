class Solution {
    // k letters of word match so far. Returns how many match once letter is read too.
    private int growMatch(String word, int[] fail, int k, char letter) {
        while (k > 0 && letter != word.charAt(k)) k = fail[k - 1];
        if (letter == word.charAt(k)) k++;
        return k;
    }

    // table[i] is the length of the longest shorter prefix of word that also ends at letter i.
    private int[] failTable(String word) {
        int m = word.length();
        int[] table = new int[m];
        int k = 0;
        for (int i = 1; i < m; i++) {
            k = growMatch(word, table, k, word.charAt(i));
            table[i] = k;
        }
        return table;
    }

    private List<Integer> startsOf(String s, String word) {
        int m = word.length();
        int[] fail = failTable(word);
        List<Integer> hits = new ArrayList<>();
        int start = 0;  // where the word lies: the earliest start not ruled out yet
        for (int i = 0; i < s.length(); i++) {
            int k = growMatch(word, fail, i - start, s.charAt(i));
            int kept = k;
            if (k == m) {
                hits.add(start);
                kept = fail[k - 1];  // a match can begin inside the last one
            }
            start = i - kept + 1;
        }
        return hits;
    }

    public List<List<Integer>> findAllOccurrences(String s, String[] words) {
        List<List<Integer>> result = new ArrayList<>();
        for (String word : words) result.add(startsOf(s, word));
        return result;
    }
}
