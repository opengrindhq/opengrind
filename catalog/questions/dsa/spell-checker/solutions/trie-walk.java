class Solution {
    public List<String> spellChecker(String[] dictionary, String query) {
        Set<String> known = new HashSet<>(Arrays.asList(dictionary));
        if (known.contains(query)) return new ArrayList<>();
        List<Map<Character, Integer>> edges = new ArrayList<>();
        List<List<String>> words = new ArrayList<>();
        edges.add(new HashMap<>());
        words.add(new ArrayList<>());
        for (String word : dictionary) {
            int node = 0;
            for (char ch : word.toCharArray()) {
                Integer child = edges.get(node).get(ch);
                if (child == null) {
                    child = edges.size();
                    edges.get(node).put(ch, child);
                    edges.add(new HashMap<>());
                    words.add(new ArrayList<>());
                }
                node = child;
                words.get(node).add(word);
            }
        }
        int node = 0;
        for (char ch : query.toCharArray()) {
            Integer child = edges.get(node).get(ch);
            if (child == null) break;
            node = child;
        }
        if (node == 0) return new ArrayList<>();
        return words.get(node);
    }
}
