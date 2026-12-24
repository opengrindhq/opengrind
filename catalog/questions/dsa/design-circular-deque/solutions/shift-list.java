import java.util.ArrayList;
import java.util.List;

class MyCircularDeque {
    private final int k;
    private final List<Integer> items;  // front first

    public MyCircularDeque(int k) {
        this.k = k;
        this.items = new ArrayList<>();
    }

    public boolean insertFront(int value) {
        if (isFull()) return false;
        items.add(0, value);  // every other item moves one place right
        return true;
    }

    public boolean insertLast(int value) {
        if (isFull()) return false;
        items.add(value);
        return true;
    }

    public boolean deleteFront() {
        if (isEmpty()) return false;
        items.remove(0);  // every other item moves one place left
        return true;
    }

    public boolean deleteLast() {
        if (isEmpty()) return false;
        items.remove(items.size() - 1);
        return true;
    }

    public int getFront() {
        return isEmpty() ? -1 : items.get(0);
    }

    public int getRear() {
        return isEmpty() ? -1 : items.get(items.size() - 1);
    }

    public boolean isEmpty() {
        return items.isEmpty();
    }

    public boolean isFull() {
        return items.size() == k;
    }
}
