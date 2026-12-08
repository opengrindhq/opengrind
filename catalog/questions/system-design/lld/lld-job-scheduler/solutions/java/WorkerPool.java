/** A fixed number of workers, W-1 upwards. The lowest free one is taken first. */
class WorkerPool {
    private final boolean[] busy;

    WorkerPool(int size) {
        busy = new boolean[Math.max(0, size)];
    }

    boolean hasFree() {
        for (boolean taken : busy) {
            if (!taken) return true;
        }
        return false;
    }

    int take() {
        for (int i = 0; i < busy.length; i++) {
            if (!busy[i]) {
                busy[i] = true;
                return i + 1;
            }
        }
        return 0;
    }

    void release(int worker) {
        busy[worker - 1] = false;
    }
}
