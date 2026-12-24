class Solution {
    public boolean canReach(String s, int minJump, int maxJump) {
        int n = s.length();
        boolean[] reachable = new boolean[n];
        reachable[0] = true;
        for (int i = 1; i < n; i++) {
            // A jump to i can start at any position from start to end. While end is negative, there is none.
            int start = Math.max(0, i - maxJump);
            int end = i - minJump;
            if (s.charAt(i) == '1') continue;
            for (int j = start; j <= end; j++) {
                if (reachable[j]) {
                    reachable[i] = true;
                    break;
                }
            }
        }
        return reachable[n - 1];
    }
}
