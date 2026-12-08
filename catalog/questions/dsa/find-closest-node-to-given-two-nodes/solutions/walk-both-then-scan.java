class Solution {
    public int closestMeetingNode(int[] edges, int node1, int node2) {
        int n = edges.length;
        int[] from1 = new int[n];
        int[] from2 = new int[n];
        Arrays.fill(from1, -1);
        Arrays.fill(from2, -1);
        int city = node1, count = 0;
        while (city != -1 && from1[city] == -1) {
            from1[city] = count;
            city = edges[city];
            count++;
        }
        city = node2;
        count = 0;
        while (city != -1 && from2[city] == -1) {
            from2[city] = count;
            city = edges[city];
            count++;
        }
        int best = -1, bestLonger = 0;
        for (int i = 0; i < n; i++) {
            if (from1[i] == -1 || from2[i] == -1) continue;
            int longer = Math.max(from1[i], from2[i]);
            if (best == -1 || longer < bestLonger) {
                best = i;
                bestLonger = longer;
            }
        }
        return best;
    }
}
