import java.util.ArrayList;
import java.util.List;

class SnakeGame {
    private final int width, height;
    private final int[][] food;
    private int nextFood = 0;
    private List<int[]> body = new ArrayList<>();
    private int score = 0;
    private boolean over = false;

    public SnakeGame(int width, int height, int[][] food) {
        this.width = width;
        this.height = height;
        this.food = food;
        body.add(new int[]{0, 0});
    }

    public int move(String direction) {
        if (over) return -1;
        int dr = 0, dc = 0;
        if (direction.equals("U")) dr = -1;
        else if (direction.equals("D")) dr = 1;
        else if (direction.equals("L")) dc = -1;
        else dc = 1;
        int r = body.get(0)[0] + dr, c = body.get(0)[1] + dc;
        if (r < 0 || r >= height || c < 0 || c >= width) {
            over = true;
            return -1;
        }
        boolean eats = nextFood < food.length && food[nextFood][0] == r && food[nextFood][1] == c;
        List<int[]> rest = new ArrayList<>(body.subList(0, eats ? body.size() : body.size() - 1));
        for (int[] cell : rest) {
            if (cell[0] == r && cell[1] == c) {
                over = true;
                return -1;
            }
        }
        List<int[]> moved = new ArrayList<>();
        moved.add(new int[]{r, c});
        moved.addAll(rest);
        body = moved;
        if (eats) {
            nextFood++;
            score++;
        }
        return score;
    }
}
