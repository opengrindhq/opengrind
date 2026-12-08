class Solution {
    public boolean asteroidsDestroyed(int mass, int[] asteroids) {
        int[] order = asteroids.clone();
        Arrays.sort(order);
        long current = mass;
        for (int a : order) {
            if (a > current) {
                return false;
            }
            current += a;
        }
        return true;
    }
}
