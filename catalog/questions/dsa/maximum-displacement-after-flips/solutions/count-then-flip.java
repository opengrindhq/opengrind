class Solution {
    public int maxDisplacement(String commands, int flips) {
        int forward = 0;
        for (int i = 0; i < commands.length(); i++) {
            if (commands.charAt(i) == 'S') forward++;
        }
        int back = commands.length() - forward;
        int start = forward - back;
        int up = start - 2 * flips + 4 * Math.min(flips, back);
        int down = start + 2 * flips - 4 * Math.min(flips, forward);
        return Math.max(Math.abs(up), Math.abs(down));
    }
}
