class FrontMiddleBackQueue {
    private final List<Integer> items = new ArrayList<>();

    public FrontMiddleBackQueue() {}

    public void pushFront(int val) {
        int place = 0;
        items.add(place, val);
    }

    public void pushMiddle(int val) {
        int place = items.size() / 2;
        items.add(place, val);
    }

    public void pushBack(int val) {
        int place = items.size();
        items.add(place, val);
    }

    public int popFront() {
        if (items.isEmpty()) return -1;
        int place = 0;
        return items.remove(place);
    }

    public int popMiddle() {
        if (items.isEmpty()) return -1;
        int place = (items.size() - 1) / 2;  // the frontmost of the two middle items when the count is even
        return items.remove(place);
    }

    public int popBack() {
        if (items.isEmpty()) return -1;
        int place = items.size() - 1;
        return items.remove(place);
    }
}
