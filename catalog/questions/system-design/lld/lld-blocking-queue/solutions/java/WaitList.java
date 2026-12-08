import java.util.ArrayList;
import java.util.List;

/** The threads waiting on one side, oldest first. */
class WaitList {
    private final List<Waiter> waiters = new ArrayList<>();

    void add(Waiter waiter) {
        waiters.add(waiter);
    }

    Waiter poll() {
        return waiters.isEmpty() ? null : waiters.remove(0);
    }

    boolean has(String thread) {
        for (Waiter waiter : waiters) {
            if (waiter.thread.equals(thread)) {
                return true;
            }
        }
        return false;
    }

    Waiter remove(String thread) {
        for (int i = 0; i < waiters.size(); i++) {
            if (waiters.get(i).thread.equals(thread)) {
                return waiters.remove(i);
            }
        }
        return null;
    }

    List<Waiter> expire(long now) {
        List<Waiter> gone = new ArrayList<>();
        List<Waiter> kept = new ArrayList<>();
        for (Waiter waiter : waiters) {
            if (waiter.deadline != Waiter.NO_DEADLINE && waiter.deadline <= now) {
                gone.add(waiter);
            } else {
                kept.add(waiter);
            }
        }
        waiters.clear();
        waiters.addAll(kept);
        return gone;
    }

    List<Waiter> all() {
        return new ArrayList<>(waiters);
    }

    List<Waiter> drain() {
        List<Waiter> everyone = new ArrayList<>(waiters);
        waiters.clear();
        return everyone;
    }

    boolean isEmpty() {
        return waiters.isEmpty();
    }
}
