/** One submitted task: what it costs, how it ends, and where it is now. */
class Task {
    final String id;
    final String name;
    final int cost;
    final int priority;
    final boolean fails;
    String status = "queued";
    String worker = "";
    long finishAt = 0;

    Task(String id, String name, int cost, int priority, boolean fails) {
        this.id = id;
        this.name = name;
        this.cost = cost;
        this.priority = priority;
        this.fails = fails;
    }
}
