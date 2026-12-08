import java.util.HashSet;
import java.util.PriorityQueue;
import java.util.Set;
import java.util.TreeSet;

class ExamRoom {
    private final int n;
    private final TreeSet<Integer> students = new TreeSet<>();   // seats taken, in order
    // Open gaps, keyed by (left, right); -1 and n stand for the two walls of the row.
    private final Set<Long> live = new HashSet<>();
    // Candidate gaps as {-distance, seat, left, right}: most distance first, then lowest seat.
    private final PriorityQueue<int[]> heap = new PriorityQueue<>((a, b) -> {
        for (int i = 0; i < 4; i++) {
            if (a[i] != b[i]) return Integer.compare(a[i], b[i]);
        }
        return 0;
    });

    public ExamRoom(int n) {
        this.n = n;
    }

    private long key(int left, int right) {
        return (long) (left + 1) * (n + 2) + (right + 1);
    }

    private void offer(int left, int right) {
        if (left == -1 && right == n) return;
        int seat, dist;
        if (left == -1) {
            if (right == 0) return;
            seat = 0;
            dist = right;
        } else if (right == n) {
            if (left == n - 1) return;
            seat = n - 1;
            dist = n - 1 - left;
        } else {
            if (right - left < 2) return;
            dist = (right - left) / 2;
            seat = left + dist;
        }
        live.add(key(left, right));
        heap.offer(new int[] {-dist, seat, left, right});
    }

    public int seat() {
        int left = -1, right = n, p = 0;
        if (!students.isEmpty()) {
            while (true) {
                int[] top = heap.poll();
                if (live.contains(key(top[2], top[3]))) {
                    left = top[2];
                    right = top[3];
                    p = top[1];
                    break;
                }
            }
            live.remove(key(left, right));
        }
        students.add(p);
        offer(left, p);
        offer(p, right);
        return p;
    }

    public void leave(int p) {
        Integer lower = students.lower(p);
        Integer higher = students.higher(p);
        int left = lower == null ? -1 : lower;
        int right = higher == null ? n : higher;
        students.remove(p);
        live.remove(key(left, p));
        live.remove(key(p, right));
        offer(left, right);
    }
}
