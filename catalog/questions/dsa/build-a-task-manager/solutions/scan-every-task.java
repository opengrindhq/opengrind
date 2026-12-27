class TaskManager {
    private final Map<Integer, Integer> owner = new HashMap<>();    // task id -> user id
    private final Map<Integer, Integer> current = new HashMap<>();  // task id -> current priority

    public TaskManager(int[][] tasks) {
        for (int[] t : tasks) add(t[0], t[1], t[2]);
    }

    public void add(int userId, int taskId, int priority) {
        owner.put(taskId, userId);
        current.put(taskId, priority);
    }

    public void edit(int taskId, int newPriority) {
        current.put(taskId, newPriority);
    }

    public void rmv(int taskId) {
        owner.remove(taskId);
        current.remove(taskId);
    }

    public int execTop() {
        int best = -1, bestPriority = -1;
        for (Map.Entry<Integer, Integer> entry : current.entrySet()) {
            int taskId = entry.getKey(), priority = entry.getValue();
            // A higher priority wins; on a tie, the higher task id wins.
            boolean better = priority > bestPriority || (priority == bestPriority && taskId > best);
            if (better) {
                best = taskId;
                bestPriority = priority;
            }
        }
        if (best == -1) return -1;
        int user = owner.remove(best);
        current.remove(best);
        return user;
    }
}
