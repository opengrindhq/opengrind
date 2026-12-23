class Solution {
    private String text;
    private Set<String> words;
    private List<String> results;

    public List<String> wordBreak(String s, List<String> wordDict) {
        this.text = s;
        this.words = new HashSet<>(wordDict);
        this.results = new ArrayList<>();
        go(0, new ArrayList<>());
        return results;
    }

    // pieces is a copy for each call, so nothing has to be undone.
    private void go(int start, List<String> pieces) {
        if (start == text.length()) {
            results.add(String.join(" ", pieces));
            return;
        }
        for (int end = start + 1; end <= text.length(); end++) {
            String piece = text.substring(start, end);
            if (words.contains(piece)) {
                List<String> longer = new ArrayList<>(pieces);
                longer.add(piece);
                go(end, longer);
            }
        }
    }
}
