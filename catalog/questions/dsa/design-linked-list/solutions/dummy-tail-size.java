class MyLinkedList {
    private static class Cell {
        int val;
        Cell next;

        Cell(int val, Cell next) {
            this.val = val;
            this.next = next;
        }
    }

    private final Cell head = new Cell(0, null);  // placeholder in front of the first value
    private Cell tail = head;
    private int size = 0;

    public MyLinkedList() {
    }

    public int get(int index) {
        if (index < 0 || index >= size) return -1;
        Cell node = head.next;
        for (int i = 0; i < index; i++) node = node.next;
        return node.val;
    }

    public void addAtHead(int val) {
        addAtIndex(0, val);
    }

    public void addAtTail(int val) {
        Cell node = new Cell(val, null);
        tail.next = node;
        tail = node;
        size++;
    }

    public void addAtIndex(int index, int val) {
        if (index > size) return;
        if (index == size) {
            addAtTail(val);
            return;
        }
        Cell prev = head;
        for (int i = 0; i < index; i++) prev = prev.next;
        prev.next = new Cell(val, prev.next);
        size++;
    }

    public void deleteAtIndex(int index) {
        if (index < 0 || index >= size) return;
        Cell prev = head;
        for (int i = 0; i < index; i++) prev = prev.next;
        prev.next = prev.next.next;
        if (index == size - 1) tail = prev;
        size--;
    }
}
