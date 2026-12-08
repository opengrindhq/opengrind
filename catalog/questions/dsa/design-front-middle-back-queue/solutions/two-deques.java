class FrontMiddleBackQueue {
    // The front part holds the first ceil(n / 2) items, so its last item is the middle.
    private final Deque<Integer> front = new ArrayDeque<>();
    private final Deque<Integer> back = new ArrayDeque<>();

    private void rebalance() {
        if (front.size() > back.size() + 1) {
            back.addFirst(front.pollLast());
        } else if (front.size() < back.size()) {
            front.addLast(back.pollFirst());
        }
    }

    public FrontMiddleBackQueue() {}

    public void pushFront(int val) {
        front.addFirst(val);
        rebalance();
    }

    public void pushMiddle(int val) {
        if (front.size() == back.size()) {
            front.addLast(val);
        } else {
            // The old middle moves across the cut, and the new item takes its place.
            back.addFirst(front.pollLast());
            front.addLast(val);
        }
    }

    public void pushBack(int val) {
        back.addLast(val);
        rebalance();
    }

    public int popFront() {
        if (front.isEmpty()) return -1;
        int val = front.pollFirst();
        rebalance();
        return val;
    }

    public int popMiddle() {
        if (front.isEmpty()) return -1;
        int val = front.pollLast();
        rebalance();
        return val;
    }

    public int popBack() {
        int val;
        if (!back.isEmpty()) {
            val = back.pollLast();
        } else if (!front.isEmpty()) {
            val = front.pollLast();
        } else {
            return -1;
        }
        rebalance();
        return val;
    }
}
