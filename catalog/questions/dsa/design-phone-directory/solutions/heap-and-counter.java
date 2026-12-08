import java.util.PriorityQueue;

class PhoneDirectory {
    // Numbers at or above `fresh` have never been handed out. `freed` holds released numbers, smallest first;
    // every one of them is below `fresh`.
    private final boolean[] taken;
    private int fresh = 0;
    private final PriorityQueue<Integer> freed = new PriorityQueue<>();

    public PhoneDirectory(int maxNumbers) {
        taken = new boolean[maxNumbers];
    }

    public int get() {
        int number;
        if (!freed.isEmpty()) {
            number = freed.poll();
        } else if (fresh < taken.length) {
            number = fresh++;
        } else {
            return -1;
        }
        taken[number] = true;
        return number;
    }

    public boolean check(int number) {
        return !taken[number];
    }

    public void release(int number) {
        if (taken[number]) {
            taken[number] = false;
            freed.offer(number);
        }
    }
}
