import java.util.ArrayDeque;
import java.util.Deque;

/** Deals the seven shapes in bags: each bag holds every shape once, shuffled, so no shape waits long. */
class PieceBag {
    private static final String LETTERS = "IOTSZJL";

    private final SeededRandom random;
    private final Deque<Character> queue = new ArrayDeque<>();

    PieceBag(long seed) {
        random = new SeededRandom(seed);
    }

    private void refill() {
        char[] bag = LETTERS.toCharArray();
        for (int i = bag.length - 1; i > 0; i--) {
            int j = random.below(i + 1);
            char swap = bag[i];
            bag[i] = bag[j];
            bag[j] = swap;
        }
        for (char letter : bag) {
            queue.addLast(letter);
        }
    }

    char take() {
        if (queue.isEmpty()) {
            refill();
        }
        return queue.pollFirst();
    }

    char peek() {
        if (queue.isEmpty()) {
            refill();
        }
        return queue.peekFirst();
    }
}
