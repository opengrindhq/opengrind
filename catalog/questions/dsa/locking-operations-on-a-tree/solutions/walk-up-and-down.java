class TreeLocks {
    private final int[] parent;
    private final List<List<Integer>> children = new ArrayList<>();
    private final int[] owner;  // 0 means unlocked; users are 1 and up

    public TreeLocks(int[] parent) {
        this.parent = parent;
        this.owner = new int[parent.length];
        for (int i = 0; i < parent.length; i++) children.add(new ArrayList<>());
        for (int node = 1; node < parent.length; node++) children.get(parent[node]).add(node);
    }

    public boolean lock(int num, int user) {
        if (owner[num] != 0) return false;
        owner[num] = user;
        return true;
    }

    public boolean unlock(int num, int user) {
        if (owner[num] != user) return false;
        owner[num] = 0;
        return true;
    }

    public boolean upgrade(int num, int user) {
        if (owner[num] != 0) return false;
        for (int ancestor = parent[num]; ancestor != -1; ancestor = parent[ancestor]) {
            if (owner[ancestor] != 0) return false;
        }
        // Walk the whole subtree below num, collecting the locked nodes.
        List<Integer> lockedBelow = new ArrayList<>();
        Deque<Integer> waiting = new ArrayDeque<>(children.get(num));
        while (!waiting.isEmpty()) {
            int node = waiting.pop();
            if (owner[node] != 0) lockedBelow.add(node);
            waiting.addAll(children.get(node));
        }
        if (lockedBelow.isEmpty()) return false;
        for (int node : lockedBelow) owner[node] = 0;
        owner[num] = user;
        return true;
    }
}
