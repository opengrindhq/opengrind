import java.util.ArrayDeque;
import java.util.HashSet;
import java.util.Set;

class SnakeGame {
    private final int width, height;
    private int score = 0;
    private boolean over = false;
    private final ArrayDeque<int[]> food = new ArrayDeque<>();
    private final ArrayDeque<int[]> body = new ArrayDeque<>();
    private final Set<Long> cells = new HashSet<>();

    public SnakeGame(int width, int height, int[][] food) {
        this.width = width;
        this.height = height;
        for (int[] f : food) this.food.addLast(f);
        body.addFirst(new int[]{0, 0});
        cells.add(key(0, 0));
    }

    private static long key(int r, int c) {
        return (long) r * 1000 + c;
    }

    public int move(String direction) {
        if (over) return -1;
        int dr = 0, dc = 0;
        if (direction.equals("U")) dr = -1;
        else if (direction.equals("D")) dr = 1;
        else if (direction.equals("L")) dc = -1;
        else dc = 1;
        int[] head = body.peekFirst();
        int r = head[0] + dr, c = head[1] + dc;
        if (r < 0 || r >= height || c < 0 || c >= width) {
            over = true;
            return -1;
        }
        int[] next = food.peekFirst();
        boolean eats = next != null && next[0] == r && next[1] == c;
        if (!eats) {
            int[] tail = body.pollLast();
            cells.remove(key(tail[0], tail[1]));
        }
        if (cells.contains(key(r, c))) {
            over = true;
            return -1;
        }
        body.addFirst(new int[]{r, c});
        cells.add(key(r, c));
        if (eats) {
            food.pollFirst();
            score++;
        }
        return score;
    }
}
