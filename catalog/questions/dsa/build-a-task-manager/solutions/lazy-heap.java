class TaskManager {
    private final Map<Integer, Integer> owner = new HashMap<>();    // task id -> user id
    private final Map<Integer, Integer> current = new HashMap<>();  // task id -> current priority
    // {priority, task id}, highest first; an entry is stale unless it matches current.get(task id)
    private final PriorityQueue<int[]> heap = new PriorityQueue<>((a, b) ->
        a[0] != b[0] ? Integer.compare(b[0], a[0]) : Integer.compare(b[1], a[1]));

    public TaskManager(int[][] tasks) {
        for (int[] t : tasks) add(t[0], t[1], t[2]);
    }

    public void add(int userId, int taskId, int priority) {
        owner.put(taskId, userId);
        current.put(taskId, priority);
        heap.offer(new int[]{priority, taskId});
    }

    public void edit(int taskId, int newPriority) {
        current.put(taskId, newPriority);
        heap.offer(new int[]{newPriority, taskId});
    }

    public void rmv(int taskId) {
        owner.remove(taskId);
        current.remove(taskId);
    }

    public int execTop() {
        while (!heap.isEmpty()) {
            int[] top = heap.peek();
            int priority = top[0], taskId = top[1];
            Integer now = current.get(taskId);  // null once the task has run or been removed
            heap.poll();
            if (now != null && now == priority) {
                int userId = owner.remove(taskId);
                current.remove(taskId);
                return userId;
            }
        }
        return -1;
    }
}
