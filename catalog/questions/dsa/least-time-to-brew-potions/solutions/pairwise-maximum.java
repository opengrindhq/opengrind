class Solution {
    public long minTime(int[] skill, int[] mana) {
        int n = skill.length, m = mana.length;
        long[] prefix = new long[n + 1];
        for (int i = 0; i < n; i++) prefix[i + 1] = prefix[i] + skill[i];
        long total = 0;
        for (int j = 0; j + 1 < m; j++) {
            long a = mana[j], b = mana[j + 1];
            long gap = 0;
            for (int i = 0; i < n; i++) {
                // Each time is counted from its own potion's start.
                long leaves = a * prefix[i + 1];
                long arrives = b * prefix[i];
                long need = leaves - arrives;
                gap = Math.max(gap, need);
            }
            total += gap;
        }
        return total + prefix[n] * mana[m - 1];
    }
}
