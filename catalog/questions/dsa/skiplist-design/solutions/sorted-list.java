class Skiplist {
    private static final class Node {
        final int val;
        Node next;

        Node(int val, Node next) {
            this.val = val;
            this.next = next;
        }
    }

    private final Node head = new Node(-1, null);  // smaller than every value, so every walk starts from it

    // The last node whose value is below num.
    private Node lastBelow(int num) {
        Node node = head;
        while (node.next != null && node.next.val < num) node = node.next;
        return node;
    }

    public Skiplist() {}

    public boolean search(int target) {
        Node at = head;
        while (at.next != null && at.next.val < target) at = at.next;
        Node found = at.next;  // the first value that is not below target
        return found != null && found.val == target;
    }

    public void add(int num) {
        Node before = lastBelow(num);
        before.next = new Node(num, before.next);
    }

    public boolean erase(int num) {
        Node before = lastBelow(num);
        Node target = before.next;
        if (target == null || target.val != num) return false;
        before.next = target.next;
        return true;
    }
}
