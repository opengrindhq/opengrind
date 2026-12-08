class MyQueue {
    private static class QNode {
        int val;
        QNode next;
        QNode(int v) { val = v; }
    }

    private QNode head;
    private QNode tail;

    public MyQueue() {}

    public void push(int x) {
        QNode node = new QNode(x);
        if (tail == null) {
            head = node;
            tail = node;
        } else {
            tail.next = node;
            tail = node;
        }
    }

    public int pop() {
        if (head == null) return -1;
        QNode node = head;
        head = node.next;
        if (head == null) tail = null;
        return node.val;
    }
}
