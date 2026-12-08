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
        head = (head - 1 + k) % k;
        slots[head] = value;
        size++;
        return true;
    }

    public boolean insertLast(int value) {
        if (isFull()) return false;
        slots[(head + size) % k] = value;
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
        return isEmpty() ? -1 : slots[(head + size - 1) % k];
    }

    public boolean isEmpty() {
        return size == 0;
    }

    public boolean isFull() {
        return size == k;
    }
}
