import java.util.ArrayList;
import java.util.Collections;
import java.util.List;

class ExamRoom {
    private final int n;
    private final List<Integer> students = new ArrayList<>();   // seats taken, ascending

    public ExamRoom(int n) {
        this.n = n;
    }

    public int seat() {
        List<Integer> s = students;
        int p = 0;
        if (!s.isEmpty()) {
            int best = -1;
            p = -1;
            if (s.get(0) > 0) {
                best = s.get(0);
                p = 0;
            }
            for (int i = 0; i + 1 < s.size(); i++) {
                int a = s.get(i), b = s.get(i + 1);
                int dist = (b - a) / 2;   // the middle seat, this far from the nearer student
                int mid = a + dist;
                if (b - a >= 2 && dist > best) {
                    best = dist;
                    p = mid;
                }
            }
            int last = s.get(s.size() - 1);
            if (last < n - 1 && n - 1 - last > best) p = n - 1;
        }
        // p is free, so the search gives -(place to insert) - 1.
        students.add(-Collections.binarySearch(students, p) - 1, p);
        return p;
    }

    public void leave(int p) {
        students.remove(Collections.binarySearch(students, p));
    }
}
