class Solution {
    public int maxDisplacement(String commands, int flips) {
        int forward = 0;
        for (int i = 0; i < commands.length(); i++) {
            if (commands.charAt(i) == 'S') forward++;
        }
        int back = commands.length() - forward;
        int start = forward - back;
        int up = start;
        int down = start;
        for (int flip = 1; flip <= flips; flip++) {
            int upMove = flip <= back ? 2 : -2;
            int downMove = flip <= forward ? -2 : 2;
            up += upMove;
            down += downMove;
        }
        return Math.max(Math.abs(up), Math.abs(down));
    }
}
