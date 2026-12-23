class Solution {
    public int[] avoidFlood(int[] rains) {
        int n = rains.length;
        int[] dryDays = new int[n];
        int m = 0;
        for (int day = 0; day < n; day++) {
            if (rains[day] == 0) dryDays[m++] = day;
        }
        int[] nextFree = new int[m + 1];
        for (int k = 0; k <= m; k++) nextFree[k] = k;
        int[] ans = new int[n];
        Arrays.fill(ans, -1);
        Map<Integer, Integer> lastRain = new HashMap<>();
        for (int day = 0; day < n; day++) {
            int lake = rains[day];
            if (lake == 0) continue;
            Integer last = lastRain.get(lake);
            if (last != null) {
                // First dry index whose day is after the lake's last rain.
                int lo = 0, hi = m;
                while (lo < hi) {
                    int mid = (lo + hi) >>> 1;
                    if (dryDays[mid] > last) hi = mid; else lo = mid + 1;
                }
                int first = lo;
                int k = first;
                while (nextFree[k] != k) {
                    nextFree[k] = nextFree[nextFree[k]];
                    k = nextFree[k];
                }
                if (k == m || dryDays[k] > day) return new int[0];
                nextFree[k] = k + 1;
                ans[dryDays[k]] = lake;
            }
            lastRain.put(lake, day);
        }
        int spare = 1;
        for (int r : rains) spare = Math.max(spare, r + 1);
        for (int i = 0; i < m; i++) {
            if (ans[dryDays[i]] == -1) ans[dryDays[i]] = spare;
        }
        return ans;
    }
}
