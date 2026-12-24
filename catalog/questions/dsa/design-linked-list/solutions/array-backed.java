class MyLinkedList {
    private final List<Integer> items = new ArrayList<>();

    public MyLinkedList() {
    }

    public int get(int index) {
        return 0 <= index && index < items.size() ? items.get(index) : -1;
    }

    public void addAtHead(int val) {
        items.add(0, val);
    }

    public void addAtTail(int val) {
        items.add(val);
    }

    public void addAtIndex(int index, int val) {
        if (0 <= index && index <= items.size()) items.add(index, val);
    }

    public void deleteAtIndex(int index) {
        if (0 <= index && index < items.size()) items.remove(index);
    }
}
