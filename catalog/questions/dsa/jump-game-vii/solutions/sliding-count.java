class Solution {
    public boolean canReach(String s, int minJump, int maxJump) {
        int n = s.length();
        boolean[] reachable = new boolean[n];
        reachable[0] = true;
        int ahead = 0;  // how many positions from start to end are reachable
        for (int i = 1; i < n; i++) {
            int start = Math.max(0, i - maxJump);
            int end = i - minJump;
            if (end >= 0 && reachable[end]) ahead++;
            if (start > 0 && reachable[start - 1]) ahead--;
            reachable[i] = s.charAt(i) == '0' && ahead > 0;
        }
        return reachable[n - 1];
    }
}
