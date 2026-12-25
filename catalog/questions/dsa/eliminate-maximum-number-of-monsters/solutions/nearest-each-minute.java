class Solution {
    public int eliminateMaximum(int[] dist, int[] speed) {
        int n = dist.length;
        int[] arrivals = new int[n];
        List<Integer> alive = new ArrayList<>();
        for (int i = 0; i < n; i++) {
            int whole = dist[i] / speed[i];  // full minutes it walks
            int left = dist[i] % speed[i];   // what is still to go after them
            // The first whole minute at which this monster is in the city.
            arrivals[i] = left > 0 ? whole + 1 : whole;
            alive.add(i);
        }
        int shots = 0;
        while (!alive.isEmpty()) {
            int at = 0;
            for (int k = 1; k < alive.size(); k++) {
                if (arrivals[alive.get(k)] < arrivals[alive.get(at)]) at = k;
            }
            int soonest = alive.get(at);
            if (arrivals[soonest] <= shots) break;
            alive.remove(at);
            shots++;
        }
        return shots;
    }
}
