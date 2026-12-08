class Solution {
    public int findWinningPlayer(int[] skills, int k) {
        int n = skills.length;
        int strongest = 0;
        for (int i = 1; i < n; i++) {
            if (skills[i] > skills[strongest]) strongest = i;
        }
        ArrayDeque<Integer> waiting = new ArrayDeque<>();
        for (int i = 1; i < n; i++) waiting.addLast(i);
        int champion = 0;
        int streak = 0;
        while (true) {
            if (champion == strongest) return champion;
            int challenger = waiting.pollFirst();
            if (skills[champion] > skills[challenger]) {
                streak++;
                waiting.addLast(challenger);
            } else {
                waiting.addLast(champion);
                champion = challenger;
                streak = 1;
            }
            if (streak == k) return champion;
        }
    }
}
