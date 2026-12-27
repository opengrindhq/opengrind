import java.util.ArrayList;
import java.util.List;

class OrderedQueue {
    private final List<Integer> line = new ArrayList<>();  // every value that joined, in arrival order
    private int head = 0;  // the front of the queue; values before it have left

    public boolean enqueue(int value) {
        for (int i = head; i < line.size(); i++) {
            int waiting = line.get(i);
            if (waiting == value) return false;
        }
        line.add(value);
        return true;
    }

    public int dequeue() {
        if (head == line.size()) return -1;
        int front = line.get(head);
        head++;
        return front;
    }

    public boolean contains(int value) {
        for (int i = head; i < line.size(); i++) {
            int waiting = line.get(i);
            if (waiting == value) return true;
        }
        return false;
    }
}
