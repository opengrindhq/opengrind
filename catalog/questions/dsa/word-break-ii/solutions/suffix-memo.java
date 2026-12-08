class Solution {
    private String text;
    private Set<String> words;
    private Map<Integer, List<List<String>>> memo;

    public List<String> wordBreak(String s, List<String> wordDict) {
        this.text = s;
        this.words = new HashSet<>(wordDict);
        this.memo = new HashMap<>();
        List<String> out = new ArrayList<>();
        for (List<String> pieces : fromIndex(0)) {
            out.add(String.join(" ", pieces));
        }
        return out;
    }

    // Every way to cut the rest of the text from this position, each as a list of pieces.
    private List<List<String>> fromIndex(int start) {
        if (memo.containsKey(start)) return memo.get(start);
        List<List<String>> found = new ArrayList<>();
        if (start == text.length()) {
            found.add(new ArrayList<>());
        } else {
            for (int end = start + 1; end <= text.length(); end++) {
                String piece = text.substring(start, end);
                if (words.contains(piece)) {
                    for (List<String> rest : fromIndex(end)) {
                        List<String> sentence = new ArrayList<>();
                        sentence.add(piece);
                        sentence.addAll(rest);
                        found.add(sentence);
                    }
                }
            }
        }
        memo.put(start, found);
        return found;
    }
}
