class Solution {
    public int[] prisonAfterNDays(int[] cells, int n) {
        int[] state = cells.clone();
        Map<String, Integer> seen = new HashMap<>();
        int day = 0;
        while (day < n) {
            String key = Arrays.toString(state);
            if (seen.containsKey(key)) {
                // This row already appeared on day `first`, so the rows repeat every `period` days.
                int first = seen.get(key);
                int period = day - first;
                int daysLeft = n - day;
                int remaining = daysLeft % period;
                for (int i = 0; i < remaining; i++) {
                    state = step(state);
                    day++;
                }
                // Day n is some whole loops after this day, so it has the same row.
                return state;
            }
            seen.put(key, day);
            state = step(state);
            day++;
        }
        return state;
    }

    private int[] step(int[] s) {
        int[] next = new int[s.length];
        for (int i = 1; i + 1 < s.length; i++) next[i] = s[i - 1] == s[i + 1] ? 1 : 0;
        return next;
    }
}
