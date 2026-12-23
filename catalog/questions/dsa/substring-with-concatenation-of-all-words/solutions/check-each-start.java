class Solution {
    public List<Integer> findSubstring(String s, String[] words) {
        int k = words[0].length();
        int m = words.length;
        int n = s.length();
        int total = k * m; // the length of a joined run
        Map<String, Integer> want = new HashMap<>();
        for (String w : words) want.merge(w, 1, Integer::sum);
        List<Integer> result = new ArrayList<>();
        for (int start = 0; start + total <= n; start++) {
            List<String> pieces = new ArrayList<>();
            for (int j = 0; j < m; j++) pieces.add(s.substring(start + j * k, start + (j + 1) * k));
            Map<String, Integer> seen = new HashMap<>();
            for (String piece : pieces) seen.merge(piece, 1, Integer::sum);
            if (seen.equals(want)) result.add(start);
        }
        return result;
    }
}
