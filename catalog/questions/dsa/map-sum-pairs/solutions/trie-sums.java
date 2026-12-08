class MapSum {
    private static class Node {
        Map<Character, Node> next = new HashMap<>();
        int total = 0;  // the sum of every value stored at or below this node
    }

    private final Node root = new Node();
    private final Map<String, Integer> values = new HashMap<>();  // the value each full key holds right now

    public MapSum() {}

    public void insert(String key, int val) {
        int delta = val - values.getOrDefault(key, 0);
        values.put(key, val);
        Node node = root;
        node.total += delta;
        for (char ch : key.toCharArray()) {
            node = node.next.computeIfAbsent(ch, c -> new Node());
            node.total += delta;
        }
    }

    public int sum(String prefix) {
        Node node = root;
        for (char ch : prefix.toCharArray()) {
            node = node.next.get(ch);
            if (node == null) return 0;
        }
        return node.total;
    }
}
