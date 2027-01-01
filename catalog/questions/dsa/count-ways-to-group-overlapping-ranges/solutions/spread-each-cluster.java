class Solution {
    public int countWays(int[][] ranges) {
        final long MOD = 1_000_000_007L;
        int n = ranges.length;
        int[] clusterOf = new int[n];  // 0 means no cluster yet
        int clusters = 0;
        long ways = 1;
        for (int first = 0; first < n; first++) {
            if (clusterOf[first] != 0) continue;
            clusters++;
            ways = ways * 2 % MOD;
            clusterOf[first] = clusters;
            List<Integer> members = new ArrayList<>();
            members.add(first);
            for (int k = 0; k < members.size(); k++) {  // members grows while we walk it
                int i = members.get(k);
                int start = ranges[i][0], end = ranges[i][1];
                List<Integer> found = new ArrayList<>();
                for (int j = 0; j < n; j++) {
                    if (clusterOf[j] == 0 && ranges[j][0] <= end && start <= ranges[j][1]) {
                        clusterOf[j] = clusters;
                        found.add(j);
                    }
                }
                members.addAll(found);
            }
        }
        return (int) ways;
    }
}
