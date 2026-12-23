class MyCircularQueue {
    private final int size;
    private final int[] items;
    private int head;
    private int count;

    public MyCircularQueue(int k) {
        size = k;
        items = new int[k];
        head = 0;
        count = 0;
    }

    public boolean enQueue(int value) {
        if (isFull()) return false;
        int slot = (head + count) % size; // the first free slot, wrapped past the end
        items[slot] = value;
        count++;
        return true;
    }

    public boolean deQueue() {
        if (isEmpty()) return false;
        head = (head + 1) % size;
        count--;
        return true;
    }

    public int front() {
        return isEmpty() ? -1 : items[head];
    }

    public int rear() {
        if (isEmpty()) return -1;
        int back = (head + count - 1) % size;
        return items[back];
    }

    public boolean isEmpty() {
        return count == 0;
    }

    public boolean isFull() {
        return count == size;
    }
}
