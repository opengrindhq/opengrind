class Solution {
    public int maxDistance(String s, int k) {
        int x = 0, y = 0;
        int best = 0;
        int steps = 0;
        for (int i = 0; i < s.length(); i++) {
            char move = s.charAt(i);
            steps++;
            if (move == 'N') y++;
            else if (move == 'S') y--;
            else if (move == 'E') x++;
            else x--;
            // Each change adds at most 2 to the distance, and only as many changes as there are moves.
            best = Math.max(best, Math.min(steps, Math.abs(x) + Math.abs(y) + 2 * k));
        }
        return best;
    }
}
