class Node {
    public int val;
    public Node prev;
    public Node next;
    public Node() {}
    public Node(int val) { this.val = val; }
    public Node(int val, Node prev, Node next) { this.val = val; this.prev = prev; this.next = next; }
}
