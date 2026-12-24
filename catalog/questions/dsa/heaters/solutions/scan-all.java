class Solution {
    public int findRadius(int[] houses, int[] heaters) {
        int radius = 0;
        for (int house : houses) {
            int nearest = Integer.MAX_VALUE;
            for (int heater : heaters) {
                int distance = Math.abs(house - heater);
                nearest = Math.min(nearest, distance);
            }
            radius = Math.max(radius, nearest);
        }
        return radius;
    }
}
