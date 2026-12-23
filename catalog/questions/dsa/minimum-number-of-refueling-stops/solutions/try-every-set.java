class Solution {
    private long furthest(List<int[]> chosen, int startFuel) {
        long fuel = startFuel;
        long at = 0;
        long reach = at + fuel; // the furthest mile the car can get to on the fuel it has
        for (int[] station : chosen) {
            int pos = station[0], amount = station[1];
            if (reach < pos) break; // it runs dry before this station
            fuel -= pos - at;
            at = pos;
            fuel += amount;
            reach = at + fuel;
        }
        return reach;
    }

    // Does any set work that adds `left` more stations to chosen, all from position `from` on?
    private boolean anyWorks(int left, int from, List<int[]> chosen, int target, int startFuel, int[][] stations) {
        if (left == 0) {
            long reach = furthest(chosen, startFuel);
            return reach >= target;
        }
        for (int i = from; i + left <= stations.length; i++) {
            chosen.add(stations[i]);
            boolean found = anyWorks(left - 1, i + 1, chosen, target, startFuel, stations);
            chosen.remove(chosen.size() - 1);
            if (found) return true;
        }
        return false;
    }

    public int minRefuelStops(int target, int startFuel, int[][] stations) {
        // Try every set of stations, smallest sets first, and return the size of the first set that works.
        for (int size = 0; size <= stations.length; size++) {
            if (anyWorks(size, 0, new ArrayList<>(), target, startFuel, stations)) return size;
        }
        return -1;
    }
}
