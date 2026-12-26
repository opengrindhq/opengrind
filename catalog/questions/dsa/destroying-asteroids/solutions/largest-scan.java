class Solution {
    public boolean asteroidsDestroyed(int mass, int[] asteroids) {
        long current = mass;
        List<Integer> remaining = new ArrayList<>();  // positions of the asteroids left
        for (int i = 0; i < asteroids.length; i++) {
            remaining.add(i);
        }
        while (!remaining.isEmpty()) {
            // Look at every asteroid left. Take the largest one the planet can beat right now.
            int best = -1;
            for (int i : remaining) {
                if (asteroids[i] <= current && (best == -1 || asteroids[i] > asteroids[best])) {
                    best = i;
                }
            }
            if (best == -1) {
                return false;
            }
            remaining.remove(Integer.valueOf(best));
            current += asteroids[best];
        }
        return true;
    }
}
