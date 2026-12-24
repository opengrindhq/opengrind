class MapSum {
    private static class Node {
        Map<Character, Node> next = new HashMap<>();
        int total = 0;  // the sum of every value stored at or below this node
    }

    private final Node root = new Node();
    private final Map<String, Integer> values = new HashMap<>();  // the value each full key holds right now

    public MapSum() {}

    public void insert(String key, int val) {
        int old = values.getOrDefault(key, 0);
        int change = val - old;  // an overwrite adds only the difference
        values.put(key, val);
        Node node = root;
        node.total += change;  // the root is on every key's path
        for (char ch : key.toCharArray()) {
            node = node.next.computeIfAbsent(ch, c -> new Node());
            int before = node.total;
            int total = before + change;
            node.total = total;
        }
    }

    public int sum(String prefix) {
        Node node = root;
        for (char ch : prefix.toCharArray()) {
            if (!node.next.containsKey(ch)) return 0;  // no key goes this way
            node = node.next.get(ch);
        }
        return node.total;
    }
}
