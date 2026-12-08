class Solution {
    public int carFleet(int target, int[] position, int[] speed) {
        int n = position.length;
        Integer[] order = new Integer[n];
        for (int i = 0; i < n; i++) order[i] = i;
        Arrays.sort(order, (a, b) -> Integer.compare(position[b], position[a]));
        long latestDist = 0, latestSpeed = 1;
        int fleets = 0;
        for (int i : order) {
            long dist = target - position[i];
            long spd = speed[i];
            if (dist * latestSpeed > latestDist * spd) {
                fleets++;
                latestDist = dist;
                latestSpeed = spd;
            }
        }
        return fleets;
    }
}
