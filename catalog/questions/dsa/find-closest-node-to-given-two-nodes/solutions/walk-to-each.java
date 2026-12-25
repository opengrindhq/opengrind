class Solution {
    public int closestMeetingNode(int[] edges, int node1, int node2) {
        int n = edges.length;
        int best = -1, bestLonger = 0;
        for (int city = 0; city < n; city++) {
            int a = roadsTo(edges, node1, city);
            int b = roadsTo(edges, node2, city);
            if (a == -1 || b == -1) continue;
            int longer = Math.max(a, b);
            if (best == -1 || longer < bestLonger) {
                best = city;
                bestLonger = longer;
            }
        }
        return best;
    }

    // Roads from start to goal, or -1 when the walk never reaches goal.
    private int roadsTo(int[] edges, int start, int goal) {
        int n = edges.length;
        int city = start;
        for (int count = 0; count < n; count++) {
            if (city == goal) return count;
            city = edges[city];
            if (city == -1) break;
        }
        return -1;
    }
}
