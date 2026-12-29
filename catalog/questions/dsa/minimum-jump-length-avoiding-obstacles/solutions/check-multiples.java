class Solution {
    public int minJumpLength(int[] obstacles) {
        Set<Integer> blocked = new HashSet<>();
        int top = 0;
        for (int obstacle : obstacles) {
            blocked.add(obstacle);
            top = Math.max(top, obstacle);
        }
        int jump = 1;
        while (true) {
            int spot = jump;
            while (spot <= top && !blocked.contains(spot)) spot += jump;
            if (spot > top) return jump;
            jump++;
        }
    }
}
