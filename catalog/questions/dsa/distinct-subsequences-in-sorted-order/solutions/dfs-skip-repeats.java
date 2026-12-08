class Solution {
    public List<String> distinctSubsequencesSorted(String s) {
        List<String> results = new ArrayList<>();
        build(s, 0, "", results);
        Collections.sort(results);
        return results;
    }

    private void build(String s, int start, String chosen, List<String> results) {
        results.add(chosen);
        Set<Character> tried = new HashSet<>();
        for (int i = start; i < s.length(); i++) {
            char c = s.charAt(i);
            if (tried.contains(c)) continue;
            tried.add(c);
            build(s, i + 1, chosen + c, results);
        }
    }
}
