import java.util.Collections;
import java.util.HashSet;
import java.util.Set;

class SmallestInfiniteSet {
    private int nextFree = 1;                          // smallest number never taken out of the infinite set
    private final Set<Integer> back = new HashSet<>();  // numbers put back and not yet taken out

    public int popSmallest() {
        if (!back.isEmpty()) {
            int num = Collections.min(back);
            back.remove(num);
            return num;
        }
        int num = nextFree;
        nextFree += 1;
        return num;
    }

    public void addBack(int num) {
        // Numbers from nextFree up are still in the set, so putting them back does nothing.
        if (num < nextFree) {
            back.add(num);
        }
    }
}
