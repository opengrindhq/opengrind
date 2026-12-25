class Solution {
    public long dividePlayers(int[] skill) {
        int[] ranked = skill.clone();
        Arrays.sort(ranked);
        int n = ranked.length;
        int target = ranked[0] + ranked[n - 1];
        long total = 0;
        for (int i = 0; i < n / 2; i++) {
            int j = n - 1 - i;
            int weaker = ranked[i], stronger = ranked[j];
            int team = weaker + stronger;
            // The weakest and strongest players left must share a team, so a wrong sum ends it.
            if (team != target) return -1;
            long product = (long) weaker * stronger;
            total += product;
        }
        return total;
    }
}
