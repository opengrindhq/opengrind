class DinnerPlates {
    private final int capacity;
    private final List<List<Integer>> stacks = new ArrayList<>();

    public DinnerPlates(int capacity) {
        this.capacity = capacity;
    }

    public void push(int val) {
        for (int i = 0; i < stacks.size(); i++) {
            if (stacks.get(i).size() < capacity) {
                stacks.get(i).add(val);
                return;
            }
        }
        stacks.add(new ArrayList<>());
        stacks.get(stacks.size() - 1).add(val);
    }

    public int pop() {
        for (int i = stacks.size() - 1; i >= 0; i--) {
            if (!stacks.get(i).isEmpty()) return popAtStack(i);
        }
        return -1;
    }

    public int popAtStack(int index) {
        if (index >= stacks.size() || stacks.get(index).isEmpty()) return -1;
        List<Integer> stack = stacks.get(index);
        return stack.remove(stack.size() - 1);
    }
}
