class Solution {
    public int minPlatforms(int[] arrival, int[] departure) {
        int[] arrivals = arrival.clone();
        int[] departures = departure.clone();
        Arrays.sort(arrivals);
        Arrays.sort(departures);
        int n = arrivals.length;
        int platforms = 0, best = 0, i = 0, j = 0;
        while (i < n) {
            int arrives = arrivals[i], leaves = departures[j];
            // An arrival at the same time as a departure takes a new platform, so arrivals go first.
            if (arrives <= leaves) {
                platforms++;
                best = Math.max(best, platforms);
                i++;
            } else {
                platforms--;
                j++;
            }
        }
        return best;
    }
}
