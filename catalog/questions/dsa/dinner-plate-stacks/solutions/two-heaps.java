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
        int leftmost = 0;
        while (!hasRoom.isEmpty()) {
            leftmost = hasRoom.peek();
            int filled = stacks.get(leftmost).size();
            if (filled < capacity) break;
            hasRoom.poll();  // full now, so it has no room
        }
        if (hasRoom.isEmpty()) {
            leftmost = stacks.size();
            stacks.add(new ArrayList<>());
            hasRoom.offer(leftmost);
        }
        stacks.get(leftmost).add(val);
        hasPlates.offer(leftmost);
    }

    public int pop() {
        while (!hasPlates.isEmpty()) {
            int rightmost = hasPlates.peek();
            int plates = stacks.get(rightmost).size();
            if (plates > 0) return take(rightmost);
            hasPlates.poll();  // empty now, so it has no plates
        }
        return -1;
    }

    public int popAtStack(int index) {
        if (index >= stacks.size() || stacks.get(index).isEmpty()) return -1;
        return take(index);
    }
}
