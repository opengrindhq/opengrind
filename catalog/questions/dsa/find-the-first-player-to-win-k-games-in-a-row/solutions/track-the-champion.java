import java.util.ArrayDeque;
import java.util.Deque;

class Solution {
    public int findWinningPlayer(int[] skills, int k) {
        int n = skills.length;
        int strongest = 0;
        for (int i = 1; i < n; i++) {
            if (skills[i] > skills[strongest]) strongest = i;
        }
        Deque<Integer> queue = new ArrayDeque<>();
        for (int i = 1; i < n; i++) queue.addLast(i);
        int champion = 0;
        int streak = 0;
        while (true) {
            if (champion == strongest) return champion;
            int challenger = queue.removeFirst();
            int loser;
            if (skills[champion] > skills[challenger]) {
                loser = challenger;
                streak++;
            } else {
                loser = champion;
                champion = challenger;
                streak = 1;
            }
            queue.addLast(loser);
            if (streak == k) return champion;
        }
    }
}
