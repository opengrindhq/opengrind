class Solution {
    public int minJumpLength(int[] obstacles) {
        Set<Integer> blocked = new HashSet<>();
        int top = 0;
        for (int x : obstacles) {
            blocked.add(x);
            top = Math.max(top, x);
        }
        for (int jump = 1; ; jump++) {
            boolean hit = false;
            for (int spot = jump; spot <= top && !hit; spot += jump)
                hit = blocked.contains(spot);
            if (!hit) return jump;
        }
    }
}
