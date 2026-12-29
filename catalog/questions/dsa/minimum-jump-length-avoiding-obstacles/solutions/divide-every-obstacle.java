class Solution {
    public int minJumpLength(int[] obstacles) {
        int jump = 1;
        while (true) {
            boolean hit = false;
            for (int i = 0; i < obstacles.length; i++) {
                int remainder = obstacles[i] % jump;
                if (remainder == 0) {
                    hit = true;
                    break;
                }
            }
            if (!hit) return jump;
            jump++;
        }
    }
}
