class Solution {
    public int[] asteroidCollision(int[] asteroids) {
        int[] survivors = new int[asteroids.length];
        int size = 0;
        for (int asteroid : asteroids) {
            boolean alive = true;
            while (alive && asteroid < 0 && size > 0 && survivors[size - 1] > 0) {
                int top = survivors[size - 1];
                if (top < -asteroid) {
                    size--;
                } else if (top == -asteroid) {
                    size--;
                    alive = false;
                } else {
                    alive = false;
                }
            }
            if (alive) survivors[size++] = asteroid;
        }
        return Arrays.copyOf(survivors, size);
    }
}
