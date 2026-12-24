class MyCircularDeque {
    private final int k;
    private final int[] slots;
    private int head;  // slot of the front item
    private int size;

    public MyCircularDeque(int k) {
        this.k = k;
        this.slots = new int[k];
    }

    public boolean insertFront(int value) {
        if (isFull()) return false;
        int front = (head - 1 + k) % k;  // one slot back, wrapped before the start
        slots[front] = value;
        head = front;
        size++;
        return true;
    }

    public boolean insertLast(int value) {
        if (isFull()) return false;
        int slot = (head + size) % k;  // just after the last item, wrapped past the end
        slots[slot] = value;
        size++;
        return true;
    }

    public boolean deleteFront() {
        if (isEmpty()) return false;
        head = (head + 1) % k;
        size--;
        return true;
    }

    public boolean deleteLast() {
        if (isEmpty()) return false;
        size--;
        return true;
    }

    public int getFront() {
        return isEmpty() ? -1 : slots[head];
    }

    public int getRear() {
        if (isEmpty()) return -1;
        int back = (head + size - 1) % k;
        return slots[back];
    }

    public boolean isEmpty() {
        return size == 0;
    }

    public boolean isFull() {
        return size == k;
    }
}
