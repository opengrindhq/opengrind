class Solution {
    public List<List<Integer>> findAllOccurrences(String s, String[] words) {
        List<List<Integer>> result = new ArrayList<>();
        for (String word : words) {
            int m = word.length();
            int[] fail = new int[m];
            int k = 0;
            for (int i = 1; i < m; i++) {
                while (k > 0 && word.charAt(i) != word.charAt(k)) k = fail[k - 1];
                if (word.charAt(i) == word.charAt(k)) k++;
                fail[i] = k;
            }
            List<Integer> hits = new ArrayList<>();
            k = 0;
            for (int i = 0; i < s.length(); i++) {
                char ch = s.charAt(i);
                while (k > 0 && ch != word.charAt(k)) k = fail[k - 1];
                if (ch == word.charAt(k)) k++;
                if (k == m) {
                    hits.add(i - m + 1);
                    k = fail[k - 1];
                }
            }
            result.add(hits);
        }
        return result;
    }
}
