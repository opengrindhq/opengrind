class Solution {
    private String pattern;
    private int n;
    private boolean[] used;
    private List<Integer> chosen;

    public String smallestNumber(String pattern) {
        this.pattern = pattern;
        n = pattern.length() + 1;
        used = new boolean[n + 1];
        chosen = new ArrayList<>();
        place(0);
        StringBuilder out = new StringBuilder();
        for (int d : chosen) {
            out.append(d);
        }
        return out.toString();
    }

    private boolean place(int pos) {
        if (pos == n) {
            return true;
        }
        for (int d = 1; d <= n; d++) {
            if (used[d]) {
                continue;
            }
            if (pos > 0) {
                int last = chosen.get(chosen.size() - 1);
                if (pattern.charAt(pos - 1) == 'I' && !(last < d)) {
                    continue;
                }
                if (pattern.charAt(pos - 1) == 'D' && !(last > d)) {
                    continue;
                }
            }
            used[d] = true;
            chosen.add(d);
            if (place(pos + 1)) {
                return true;
            }
            chosen.remove(chosen.size() - 1);
            used[d] = false;
        }
        return false;
    }
}
