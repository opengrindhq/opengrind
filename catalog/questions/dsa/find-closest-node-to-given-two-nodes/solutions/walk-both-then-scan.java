class Solution {
    public int closestMeetingNode(int[] edges, int node1, int node2) {
        int n = edges.length;
        int[] from1 = new int[n];
        int[] from2 = new int[n];
        Arrays.fill(from1, -1);
        Arrays.fill(from2, -1);
        recordTrips(edges, node1, from1);
        recordTrips(edges, node2, from2);
        int best = -1, bestLonger = 0;
        for (int city = 0; city < n; city++) {
            if (from1[city] == -1 || from2[city] == -1) continue;
            int longer = Math.max(from1[city], from2[city]);
            // Strictly smaller only, so a tie keeps the city with the smaller number.
            if (best == -1 || longer < bestLonger) {
                best = city;
                bestLonger = longer;
            }
        }
        return best;
    }

    // Writes the roads from start to each city it reaches. The others keep -1.
    private void recordTrips(int[] edges, int start, int[] trips) {
        int city = start, count = 0;
        while (city != -1 && trips[city] == -1) {
            trips[city] = count;
            city = edges[city];
            count++;
        }
    }
}
