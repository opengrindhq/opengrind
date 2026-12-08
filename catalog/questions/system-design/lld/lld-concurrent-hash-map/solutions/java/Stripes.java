import java.util.ArrayList;
import java.util.List;

/** The locks: one holder and one queue of waiting threads for each stripe. */
class Stripes {
    private final String[] holders;
    private final List<List<String>> waiting = new ArrayList<>();

    Stripes(int count) {
        holders = new String[count];
        for (int i = 0; i < count; i++) {
            waiting.add(new ArrayList<>());
        }
    }

    int stripeOf(String key) {
        return Hashing.of(key) % holders.length;
    }

    boolean blocked(String thread, String key) {
        String holder = holders[stripeOf(key)];
        return holder != null && !holder.equals(thread);
    }

    String holder(String key) {
        String holder = holders[stripeOf(key)];
        return holder == null ? "" : holder;
    }

    /** True if the thread now holds the stripe, false if it was queued. */
    boolean acquire(String thread, String key) {
        int stripe = stripeOf(key);
        if (holders[stripe] == null) {
            holders[stripe] = thread;
            return true;
        }
        if (holders[stripe].equals(thread)) {
            return true;
        }
        if (!waiting.get(stripe).contains(thread)) {
            waiting.get(stripe).add(thread);
        }
        return false;
    }

    /** Frees the stripe if the thread holds it, and returns the thread that got it next. */
    List<String> release(String thread, String key) {
        int stripe = stripeOf(key);
        List<String> woken = new ArrayList<>();
        if (!thread.equals(holders[stripe])) {
            return woken;
        }
        List<String> queue = waiting.get(stripe);
        holders[stripe] = queue.isEmpty() ? null : queue.remove(0);
        if (holders[stripe] != null) {
            woken.add(holders[stripe]);
        }
        return woken;
    }
}
