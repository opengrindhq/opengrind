class Solution {
    private Set<String> words;
    private String endWord;
    private final List<List<String>> chains = new ArrayList<>();
    private final List<String> chain = new ArrayList<>();
    private final Set<String> onChain = new HashSet<>();

    public List<List<String>> findLadders(String beginWord, String endWord, String[] wordList) {
        words = new HashSet<>(Arrays.asList(wordList));
        this.endWord = endWord;
        List<List<String>> result = new ArrayList<>();
        if (!words.contains(endWord)) {
            return result;
        }
        chain.add(beginWord);
        onChain.add(beginWord);
        extend(beginWord);
        int shortest = Integer.MAX_VALUE;
        for (List<String> found : chains) {
            shortest = Math.min(shortest, found.size());
        }
        for (List<String> found : chains) {
            if (found.size() == shortest) {
                result.add(found);
            }
        }
        return result;
    }

    private void extend(String word) {
        if (word.equals(endWord)) {
            chains.add(new ArrayList<>(chain));
            return;
        }
        for (int i = 0; i < word.length(); i++) {
            for (char letter = 'a'; letter <= 'z'; letter++) {
                String candidate = word.substring(0, i) + letter + word.substring(i + 1);
                if (words.contains(candidate) && !onChain.contains(candidate)) {
                    onChain.add(candidate);
                    chain.add(candidate);
                    extend(candidate);
                    chain.remove(chain.size() - 1);
                    onChain.remove(candidate);
                }
            }
        }
    }
}
