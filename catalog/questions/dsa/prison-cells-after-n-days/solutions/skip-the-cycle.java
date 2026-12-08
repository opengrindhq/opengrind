class Solution {
    public int[] prisonAfterNDays(int[] cells, int n) {
        int[] state = cells.clone();
        Map<String, Integer> seen = new HashMap<>();
        int day = 0;
        while (day < n) {
            String key = Arrays.toString(state);
            if (seen.containsKey(key)) {
                int period = day - seen.get(key);
                int remaining = (n - day) % period;
                for (int i = 0; i < remaining; i++) state = step(state);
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
