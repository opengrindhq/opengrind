class Solution {
    public int bestRoundTrip(int[] values, int[][] edges, int maxTime) {
        int n = values.length;
        List<List<int[]>> roads = new ArrayList<>();
        for (int i = 0; i < n; i++) roads.add(new ArrayList<>());
        for (int[] e : edges) {
            roads.get(e[0]).add(new int[]{e[1], e[2]});
            roads.get(e[1]).add(new int[]{e[0], e[2]});
        }
        int best = 0;
        // Every trip found so far, written out node by node, with its seconds. Longer trips join the end as we read.
        List<int[]> trips = new ArrayList<>();
        List<Integer> seconds = new ArrayList<>();
        trips.add(new int[]{0});
        seconds.add(0);
        for (int i = 0; i < trips.size(); i++) {
            int[] trip = trips.get(i);
            int spent = seconds.get(i);
            int node = trip[trip.length - 1];
            int quality = 0;
            if (node == 0) {
                Set<Integer> nodes = new HashSet<>();
                for (int visited : trip) nodes.add(visited);
                for (int visited : nodes) quality += values[visited];
                best = Math.max(best, quality);
            }
            for (int[] road : roads.get(node)) {
                int next = road[0], time = road[1];
                if (spent + time > maxTime) continue;
                int[] longer = Arrays.copyOf(trip, trip.length + 1);
                longer[trip.length] = next;
                trips.add(longer);
                seconds.add(spent + time);
            }
        }
        return best;
    }
}
