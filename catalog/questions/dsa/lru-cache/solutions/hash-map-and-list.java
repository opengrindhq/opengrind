import java.util.HashMap;

class LRUCache {
    private static class CacheNode {
        int key, value;
        CacheNode prev, next;

        CacheNode(int key, int value) {
            this.key = key;
            this.value = value;
        }
    }

    private final int capacity;
    private final HashMap<Integer, CacheNode> nodes = new HashMap<>();
    // Sentinels: head.next is the most recent node; tail.prev is the least recent.
    private final CacheNode head = new CacheNode(0, 0);
    private final CacheNode tail = new CacheNode(0, 0);

    public LRUCache(int capacity) {
        this.capacity = capacity;
        head.next = tail;
        tail.prev = head;
    }

    private void unlink(CacheNode node) {
        node.prev.next = node.next;
        node.next.prev = node.prev;
    }

    private void pushFront(CacheNode node) {
        node.prev = head;
        node.next = head.next;
        head.next.prev = node;
        head.next = node;
    }

    public int get(int key) {
        CacheNode node = nodes.get(key);
        if (node == null) return -1;
        unlink(node);
        pushFront(node);
        return node.value;
    }

    public void put(int key, int value) {
        CacheNode node = nodes.get(key);
        if (node != null) {
            node.value = value;
            unlink(node);
            pushFront(node);
            return;
        }
        if (nodes.size() == capacity) {
            CacheNode oldest = tail.prev;
            unlink(oldest);
            nodes.remove(oldest.key);
        }
        node = new CacheNode(key, value);
        nodes.put(key, node);
        pushFront(node);
    }
}
