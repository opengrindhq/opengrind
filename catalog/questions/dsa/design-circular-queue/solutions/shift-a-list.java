import java.util.ArrayList;
import java.util.List;

class MyCircularQueue {
    private final int size;
    private final List<Integer> items;

    public MyCircularQueue(int k) {
        size = k;
        items = new ArrayList<>();
    }

    public boolean enQueue(int value) {
        if (isFull()) return false;
        items.add(value);
        return true;
    }

    public boolean deQueue() {
        if (isEmpty()) return false;
        items.remove(0); // every other item moves one place left
        return true;
    }

    public int front() {
        return isEmpty() ? -1 : items.get(0);
    }

    public int rear() {
        return isEmpty() ? -1 : items.get(items.size() - 1);
    }

    public boolean isEmpty() {
        return items.isEmpty();
    }

    public boolean isFull() {
        return items.size() == size;
    }
}
