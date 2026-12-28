class Solution {
    public List<List<Integer>> findAllOccurrences(String s, String[] words) {
        int n = s.length();
        List<List<Integer>> result = new ArrayList<>();
        for (String word : words) {
            int m = word.length();
            int last = n - m;  // the last start that leaves room for the word
            List<Integer> hits = new ArrayList<>();
            for (int start = 0; start <= last; start++) {
                int k = 0;
                while (k < m && s.charAt(start + k) == word.charAt(k)) k++;
                if (k == m) hits.add(start);
            }
            result.add(hits);
        }
        return result;
    }
}
