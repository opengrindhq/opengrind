class DinnerPlates {
    private final int capacity;
    private final List<List<Integer>> stacks = new ArrayList<>();
    // Stacks that may have room: the smallest index comes out first.
    private final PriorityQueue<Integer> hasRoom = new PriorityQueue<>();
    // Stacks that may hold plates: the largest index comes out first.
    private final PriorityQueue<Integer> hasPlates = new PriorityQueue<>(Collections.reverseOrder());

    public DinnerPlates(int capacity) {
        this.capacity = capacity;
    }

    private int take(int i) {
        List<Integer> stack = stacks.get(i);
        int value = stack.remove(stack.size() - 1);
        hasRoom.offer(i);
        return value;
    }

    public void push(int val) {
        while (!hasRoom.isEmpty() && stacks.get(hasRoom.peek()).size() == capacity) {
            hasRoom.poll();
        }
        if (hasRoom.isEmpty()) {
            stacks.add(new ArrayList<>());
            hasRoom.offer(stacks.size() - 1);
        }
        int i = hasRoom.peek();
        stacks.get(i).add(val);
        hasPlates.offer(i);
    }

    public int pop() {
        while (!hasPlates.isEmpty() && stacks.get(hasPlates.peek()).isEmpty()) {
            hasPlates.poll();
        }
        if (hasPlates.isEmpty()) return -1;
        return take(hasPlates.peek());
    }

    public int popAtStack(int index) {
        if (index >= stacks.size() || stacks.get(index).isEmpty()) return -1;
        return take(index);
    }
}
