class Solution {
    public int[] countSurvivors(int[] asteroids, int[] lefts, int[] rights) {
        int[] out = new int[lefts.length];
        int[] stack = new int[asteroids.length];
        for (int k = 0; k < lefts.length; k++) {
            int size = 0;
            for (int i = lefts[k]; i <= rights[k]; i++) {
                int x = asteroids[i];
                boolean alive = true;
                while (alive && x < 0 && size > 0 && stack[size - 1] > 0) {
                    int top = stack[size - 1];
                    if (top < -x) {
                        size--;
                    } else if (top == -x) {
                        size--;
                        alive = false;
                    } else {
                        alive = false;
                    }
                }
                if (alive) stack[size++] = x;
            }
            out[k] = size;
        }
        return out;
    }
}
