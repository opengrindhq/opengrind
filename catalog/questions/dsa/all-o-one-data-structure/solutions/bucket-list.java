class AllOne {
    private static class Bucket {
        final int count;
        final Set<String> keys = new HashSet<>();
        Bucket prev;
        Bucket next;

        Bucket(int count) {
            this.count = count;
        }
    }

    // Buckets run in ascending count order, between two sentinels.
    private final Bucket head = new Bucket(0);
    private final Bucket tail = new Bucket(-1);
    private final Map<String, Bucket> where = new HashMap<>();  // key -> the bucket holding it

    public AllOne() {
        head.next = tail;
        tail.prev = head;
    }

    private Bucket linkAfter(Bucket prev, int count) {
        Bucket node = new Bucket(count);
        node.prev = prev;
        node.next = prev.next;
        prev.next.prev = node;
        prev.next = node;
        return node;
    }

    private void unlink(Bucket node) {
        node.prev.next = node.next;
        node.next.prev = node.prev;
    }

    public void inc(String key) {
        Bucket node = where.getOrDefault(key, head);
        Bucket target = node.next;
        if (target.count != node.count + 1) {
            target = linkAfter(node, node.count + 1);
        }
        target.keys.add(key);
        where.put(key, target);
        if (node != head) {
            node.keys.remove(key);
            if (node.keys.isEmpty()) unlink(node);
        }
    }

    public void dec(String key) {
        Bucket node = where.get(key);
        if (node.count == 1) {
            where.remove(key);
        } else {
            Bucket target = node.prev;
            if (target.count != node.count - 1) {
                target = linkAfter(target, node.count - 1);
            }
            target.keys.add(key);
            where.put(key, target);
        }
        node.keys.remove(key);
        if (node.keys.isEmpty()) unlink(node);
    }

    public String getMaxKey() {
        Bucket node = tail.prev;
        return node == head ? "" : node.keys.iterator().next();
    }

    public String getMinKey() {
        Bucket node = head.next;
        return node == tail ? "" : node.keys.iterator().next();
    }
}
