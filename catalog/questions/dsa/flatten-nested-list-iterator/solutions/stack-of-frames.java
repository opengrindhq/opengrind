class NestedIterator {
    /** A list we are inside, and how many of its items are passed. */
    private static class Frame {
        final List<NestedInteger> items;
        int at = 0;

        Frame(List<NestedInteger> items) {
            this.items = items;
        }
    }

    private final Deque<Frame> frames = new ArrayDeque<>();

    public NestedIterator(List<NestedInteger> nestedList) {
        frames.push(new Frame(nestedList));
    }

    public boolean hasNext() {
        while (!frames.isEmpty()) {
            Frame top = frames.peek();
            if (top.at == top.items.size()) {
                frames.pop();
                continue;
            }
            NestedInteger item = top.items.get(top.at);
            if (item.isInteger()) return true;
            top.at++; // pass the sublist before stepping into it
            frames.push(new Frame(item.getList()));
        }
        return false;
    }

    public int next() {
        hasNext();
        Frame top = frames.peek();
        return top.items.get(top.at++).getInteger();
    }
}
