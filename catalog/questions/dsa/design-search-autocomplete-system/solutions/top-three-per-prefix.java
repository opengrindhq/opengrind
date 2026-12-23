class AutocompleteSystem {
    private static class Node {
        final Map<Character, Node> next = new HashMap<>();
        List<String> best = new ArrayList<>(); // the best three stored sentences that start with this node's letters
    }

    private final Map<String, Integer> counts = new HashMap<>();
    private final Node root = new Node();
    private final StringBuilder typed = new StringBuilder();
    private Node node = root; // where the typed text leads, or null when no stored sentence starts with it

    public AutocompleteSystem(String[] sentences, int[] times) {
        for (int i = 0; i < sentences.length; i++) add(sentences[i], times[i]);
    }

    private void add(String sentence, int extra) {
        counts.merge(sentence, extra, Integer::sum);
        Node node = root;
        // Only this sentence's count changed, so only the lists on its own path can change.
        for (char ch : sentence.toCharArray()) {
            node = node.next.computeIfAbsent(ch, key -> new Node());
            List<String> best = new ArrayList<>(node.best);
            best.remove(sentence);
            best.add(sentence);
            best.sort((a, b) -> {
                int byCount = counts.get(b).compareTo(counts.get(a));
                return byCount != 0 ? byCount : a.compareTo(b);
            });
            if (best.size() > 3) best.remove(3);
            node.best = best;
        }
    }

    public List<String> input(char c) {
        if (c == '#') {
            add(typed.toString(), 1);
            typed.setLength(0);
            node = root;
            return new ArrayList<>();
        }
        typed.append(c);
        if (node != null) node = node.next.get(c);
        if (node == null) return new ArrayList<>();
        return new ArrayList<>(node.best);
    }
}
