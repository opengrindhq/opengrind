class Solution {
    private String text;
    private Set<String> words;
    private Map<Integer, List<List<String>>> memo;

    public List<String> wordBreak(String s, List<String> wordDict) {
        this.text = s;
        this.words = new HashSet<>(wordDict);
        this.memo = new HashMap<>();
        List<String> sentences = new ArrayList<>();
        for (List<String> pieces : waysFrom(0)) {
            sentences.add(String.join(" ", pieces));
        }
        return sentences;
    }

    // Every way to cut the letters from start to the end, each as a list of pieces.
    private List<List<String>> waysFrom(int start) {
        if (start == text.length()) {
            return List.of(new ArrayList<>()); // nothing left: one way, with no pieces
        }
        if (!memo.containsKey(start)) {
            List<List<String>> found = new ArrayList<>();
            for (int end = start + 1; end <= text.length(); end++) {
                String piece = text.substring(start, end);
                if (words.contains(piece)) {
                    List<List<String>> rests = waysFrom(end);
                    List<List<String>> joined = new ArrayList<>();
                    for (List<String> rest : rests) {
                        List<String> way = new ArrayList<>();
                        way.add(piece);
                        way.addAll(rest);
                        joined.add(way);
                    }
                    found.addAll(joined);
                }
            }
            memo.put(start, found);
        }
        return memo.get(start);
    }
}
