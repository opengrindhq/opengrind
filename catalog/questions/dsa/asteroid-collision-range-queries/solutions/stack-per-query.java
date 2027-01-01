import java.util.ArrayList;
import java.util.List;

class Solution {
    public int[] countSurvivors(int[] asteroids, int[] lefts, int[] rights) {
        int[] out = new int[lefts.length];
        for (int k = 0; k < lefts.length; k++) {
            int l = lefts[k], r = rights[k];
            List<Integer> stack = new ArrayList<>();
            for (int i = l; i <= r; i++) {
                int x = asteroids[i];
                int size = Math.abs(x);
                boolean alive = true;
                while (alive && x < 0 && !stack.isEmpty() && stack.get(stack.size() - 1) > 0) {
                    int top = stack.get(stack.size() - 1);
                    if (top < size) {
                        stack.remove(stack.size() - 1);
                    } else if (top == size) {
                        stack.remove(stack.size() - 1);
                        alive = false;
                    } else {
                        alive = false;
                    }
                }
                if (alive) stack.add(x);
            }
            out[k] = stack.size();
        }
        return out;
    }
}
