class Solution {
    public long dividePlayers(int[] skill) {
        Arrays.sort(skill);
        int n = skill.length;
        int target = skill[0] + skill[n - 1];
        long total = 0;
        for (int i = 0; i < n / 2; i++) {
            int a = skill[i], b = skill[n - 1 - i];
            if (a + b != target) return -1;
            total += (long) a * b;
        }
        return total;
    }
}
