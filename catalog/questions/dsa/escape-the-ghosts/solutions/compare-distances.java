class Solution {
    public boolean escapeGhosts(int[][] ghosts, int[] target) {
        int mine = Math.abs(target[0]) + Math.abs(target[1]);
        for (int i = 0; i < ghosts.length; i++) {
            int dx = Math.abs(ghosts[i][0] - target[0]);
            int dy = Math.abs(ghosts[i][1] - target[1]);
            int theirs = dx + dy;
            if (theirs <= mine) return false;
        }
        return true;
    }
}
