class MyQueue {
    private static class QNode {
        int val;
        QNode next;
        QNode(int v) { val = v; }
    }

    private QNode head;

    public MyQueue() {}

    public void push(int x) {
        QNode node = new QNode(x);
        if (head == null) {
            head = node;
            return;
        }
        QNode last = head;
        while (last.next != null) {
            last = last.next;
        }
        last.next = node;
    }

    public int pop() {
        if (head == null) return -1;
        QNode node = head;
        head = node.next;
        return node.val;
    }
}
