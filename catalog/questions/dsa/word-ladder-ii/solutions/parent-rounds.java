class Solution {
    public List<List<String>> findLadders(String beginWord, String endWord, String[] wordList) {
        Set<String> words = new HashSet<>(Arrays.asList(wordList));
        List<List<String>> result = new ArrayList<>();
        if (!words.contains(endWord)) {
            return result;
        }
        Map<String, List<String>> parents = new HashMap<>();
        Set<String> seen = new HashSet<>();
        seen.add(beginWord);
        List<String> level = new ArrayList<>();
        level.add(beginWord);
        while (!level.isEmpty() && !parents.containsKey(endWord)) {
            Map<String, List<String>> found = new LinkedHashMap<>();
            for (String word : level) {
                List<String> reached = new ArrayList<>();
                for (int i = 0; i < word.length(); i++) {
                    for (char letter = 'a'; letter <= 'z'; letter++) {
                        String candidate = word.substring(0, i) + letter + word.substring(i + 1);
                        if (words.contains(candidate) && !seen.contains(candidate)) {
                            reached.add(candidate);
                            found.computeIfAbsent(candidate, k -> new ArrayList<>()).add(word);
                        }
                    }
                }
            }
            level = new ArrayList<>();
            for (Map.Entry<String, List<String>> entry : found.entrySet()) {
                seen.add(entry.getKey());
                parents.put(entry.getKey(), entry.getValue());
                level.add(entry.getKey());
            }
        }
        if (!parents.containsKey(endWord)) {
            return result;
        }
        collect(endWord, beginWord, parents, new LinkedList<>(), result);
        return result;
    }

    private void collect(String word, String beginWord, Map<String, List<String>> parents,
                         LinkedList<String> tail, List<List<String>> result) {
        if (word.equals(beginWord)) {
            List<String> chain = new ArrayList<>();
            chain.add(word);
            chain.addAll(tail);
            result.add(chain);
            return;
        }
        for (String parent : parents.get(word)) {
            tail.addFirst(word);
            collect(parent, beginWord, parents, tail, result);
            tail.removeFirst();
        }
    }
}
