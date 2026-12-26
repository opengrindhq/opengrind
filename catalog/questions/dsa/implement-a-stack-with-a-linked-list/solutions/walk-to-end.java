class LinkedStack {
    private ListNode head = null;

    public void push(int val) {
        ListNode node = new ListNode(val, null);
        if (head == null) {
            head = node;
            return;
        }
        ListNode last = head;
        while (last.next != null) {
            last = last.next;
        }
        last.next = node;
    }

    public void pop() {
        if (head == null) {
            return;
        }
        if (head.next == null) {
            head = null;
            return;
        }
        ListNode before = head;
        while (before.next.next != null) {
            before = before.next;
        }
        before.next = null;
    }

    public int top() {
        if (head == null) {
            return -1;
        }
        ListNode last = head;
        while (last.next != null) {
            last = last.next;
        }
        return last.val;
    }

    public int size() {
        int count = 0;
        ListNode node = head;
        while (node != null) {
            count++;
            node = node.next;
        }
        return count;
    }

    public boolean isEmpty() {
        return head == null;
    }
}
