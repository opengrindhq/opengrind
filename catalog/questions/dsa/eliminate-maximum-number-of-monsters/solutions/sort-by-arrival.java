class Solution {
    public int eliminateMaximum(int[] dist, int[] speed) {
        int n = dist.length;
        // The first whole minute at or after which each monster has reached the city.
        int[] arrivals = new int[n];
        for (int i = 0; i < n; i++) {
            arrivals[i] = (dist[i] + speed[i] - 1) / speed[i];
        }
        Arrays.sort(arrivals);
        for (int shot = 0; shot < n; shot++) {
            // The shot number `shot` lands at minute `shot`, and it must land before this monster arrives.
            if (arrivals[shot] <= shot) {
                return shot;
            }
        }
        return n;
    }
}
