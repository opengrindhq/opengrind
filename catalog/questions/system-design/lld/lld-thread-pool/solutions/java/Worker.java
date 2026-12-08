/** One worker, with the task it is running now, if any. */
class Worker {
    final String name;
    Task current = null;

    Worker(String name) {
        this.name = name;
    }
}
