import java.util.Random;

class Skiplist {
    private static final int MAX_LEVEL = 16;

    private static final class Node {
        final int val;
        final Node[] next;  // next[i] is the following node on list i

        Node(int val, int level) {
            this.val = val;
            this.next = new Node[level];
        }
    }

    private final Node head = new Node(-1, MAX_LEVEL);  // smaller than every value
    private final Random rng = new Random(7);

    // For each list, the last node whose value is below num.
    private Node[] predecessors(int num) {
        Node[] update = new Node[MAX_LEVEL];
        Node node = head;
        for (int lvl = MAX_LEVEL - 1; lvl >= 0; lvl--) {
            while (node.next[lvl] != null && node.next[lvl].val < num) node = node.next[lvl];
            update[lvl] = node;
        }
        return update;
    }

    public Skiplist() {}

    public boolean search(int target) {
        Node at = head;
        for (int lvl = MAX_LEVEL - 1; lvl >= 0; lvl--) {
            while (at.next[lvl] != null && at.next[lvl].val < target) at = at.next[lvl];
        }
        Node found = at.next[0];  // the first value that is not below target
        return found != null && found.val == target;
    }

    public void add(int num) {
        Node[] update = predecessors(num);
        int level = 1;
        while (level < MAX_LEVEL && rng.nextBoolean()) level++;
        Node node = new Node(num, level);
        for (int lvl = 0; lvl < level; lvl++) {
            node.next[lvl] = update[lvl].next[lvl];
            update[lvl].next[lvl] = node;
        }
    }

    public boolean erase(int num) {
        Node[] update = predecessors(num);
        Node target = update[0].next[0];
        if (target == null || target.val != num) return false;
        for (int lvl = 0; lvl < MAX_LEVEL; lvl++) {
            if (update[lvl].next[lvl] == target) update[lvl].next[lvl] = target.next[lvl];
        }
        return true;
    }
}
