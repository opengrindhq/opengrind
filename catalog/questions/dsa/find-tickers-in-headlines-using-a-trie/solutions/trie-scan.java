class Solution {
    public String[] findTickers(String[] companies, String[] tickers, String headline) {
        // trie.get(node) maps the next character to a child node. ends.get(node) holds the tickers of the names that end there.
        List<Map<Character, Integer>> trie = new ArrayList<>();
        trie.add(new HashMap<>());
        List<Set<String>> ends = new ArrayList<>();
        ends.add(new HashSet<>());
        for (int k = 0; k < companies.length; k++) {
            int node = 0;
            for (char ch : companies[k].toCharArray()) {
                Integer child = trie.get(node).get(ch);
                if (child == null) {
                    child = trie.size();
                    trie.get(node).put(ch, child);
                    trie.add(new HashMap<>());
                    ends.add(new HashSet<>());
                }
                node = child;
            }
            ends.get(node).add(tickers[k]);
        }
        boolean[] collected = new boolean[trie.size()];
        TreeSet<String> found = new TreeSet<>();
        for (int i = 0; i < headline.length(); i++) {
            int node = 0;
            for (int j = i; j < headline.length(); j++) {
                Integer child = trie.get(node).get(headline.charAt(j));
                if (child == null) break;
                node = child;
                // Each name end contributes its tickers once, however many headline positions reach it.
                if (!collected[node]) {
                    collected[node] = true;
                    found.addAll(ends.get(node));
                }
            }
        }
        return found.toArray(new String[0]);
    }
}
