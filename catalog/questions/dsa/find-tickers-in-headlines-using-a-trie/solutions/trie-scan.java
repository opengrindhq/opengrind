class Solution {
    public String[] findTickers(String[] companies, String[] tickers, String headline) {
        List<Map<Character, Integer>> trie = new ArrayList<>();
        trie.add(new HashMap<>());
        List<Set<String>> ends = new ArrayList<>();
        ends.add(new HashSet<>());
        for (int k = 0; k < companies.length; k++) {
            int node = 0;
            for (char c : companies[k].toCharArray()) {
                Integer next = trie.get(node).get(c);
                if (next == null) {
                    next = trie.size();
                    trie.get(node).put(c, next);
                    trie.add(new HashMap<>());
                    ends.add(new HashSet<>());
                }
                node = next;
            }
            ends.get(node).add(tickers[k]);
        }
        boolean[] collected = new boolean[trie.size()];
        TreeSet<String> found = new TreeSet<>();
        for (int i = 0; i < headline.length(); i++) {
            int node = 0;
            for (int j = i; j < headline.length(); j++) {
                Integer next = trie.get(node).get(headline.charAt(j));
                if (next == null) break;
                node = next;
                if (!collected[node]) {
                    collected[node] = true;
                    found.addAll(ends.get(node));
                }
            }
        }
        return found.toArray(new String[0]);
    }
}
