class Solution {
    public int[] avoidFlood(int[] rains) {
        int n = rains.length;
        int[] ans = new int[n];
        Arrays.fill(ans, -1);
        boolean[] used = new boolean[n];
        Map<Integer, Integer> lastRain = new HashMap<>();
        for (int day = 0; day < n; day++) {
            int lake = rains[day];
            if (lake == 0) continue;
            Integer last = lastRain.get(lake);
            if (last != null) {
                // The lake is full. Walk forward from its last rain and take the first dry day nobody has claimed yet.
                int d = last + 1;
                while (d < day && (rains[d] != 0 || used[d])) d++;
                if (d == day) return new int[0];
                used[d] = true;
                ans[d] = lake;
            }
            lastRain.put(lake, day);
        }
        // A dry day nobody claimed gets a lake that never rains: any number above the largest one.
        int spare = 1;
        for (int r : rains) spare = Math.max(spare, r + 1);
        for (int spareDay = 0; spareDay < n; spareDay++) {
            if (rains[spareDay] == 0 && ans[spareDay] == -1) ans[spareDay] = spare;
        }
        return ans;
    }
}
