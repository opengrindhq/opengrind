import java.util.HashMap;
import java.util.Map;

/** The squares and the jumps on them: one map from where a jump starts to where it ends. */
class Board {
    final int size;
    private final Map<Integer, Integer> jumps = new HashMap<>();

    Board(int size) {
        this.size = size;
    }

    boolean addSnake(int head, int tail) {
        return head > tail && addJump(head, tail);
    }

    boolean addLadder(int foot, int top) {
        return top > foot && addJump(foot, top);
    }

    private boolean addJump(int start, int end) {
        if (start < 1 || start >= size || end < 1 || end > size) {
            return false;
        }
        if (jumps.containsKey(start) || jumps.containsValue(start) || jumps.containsKey(end)) {
            return false;
        }
        jumps.put(start, end);
        return true;
    }

    int landOn(int square) {
        return jumps.getOrDefault(square, square);
    }
}
