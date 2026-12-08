class Solution {
    public boolean canReach(String s, int minJump, int maxJump) {
        int n = s.length();
        boolean[] reachable = new boolean[n];
        reachable[0] = true;
        int ahead = 0;
        for (int i = 1; i < n; i++) {
            if (i >= minJump && reachable[i - minJump]) ahead++;
            if (i > maxJump && reachable[i - maxJump - 1]) ahead--;
            reachable[i] = s.charAt(i) == '0' && ahead > 0;
        }
        return reachable[n - 1];
    }
}
