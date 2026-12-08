class LinkedStack {
    private ListNode head = null;
    private int count = 0;

    public void push(int val) {
        head = new ListNode(val, head);
        count++;
    }

    public void pop() {
        if (head != null) {
            head = head.next;
            count--;
        }
    }

    public int top() {
        return head == null ? -1 : head.val;
    }

    public int size() {
        return count;
    }

    public boolean isEmpty() {
        return head == null;
    }
}
