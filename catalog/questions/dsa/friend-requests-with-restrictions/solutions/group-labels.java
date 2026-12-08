class Solution {
    public boolean[] friendRequests(int n, int[][] restrictions, int[][] requests) {
        int[] group = new int[n];
        for (int i = 0; i < n; i++) group[i] = i;
        boolean[] answer = new boolean[requests.length];
        for (int r = 0; r < requests.length; r++) {
            int gu = group[requests[r][0]], gv = group[requests[r][1]];
            if (gu == gv) {
                answer[r] = true;
                continue;
            }
            boolean ok = true;
            for (int[] res : restrictions) {
                int gx = group[res[0]], gy = group[res[1]];
                if ((gx == gu && gy == gv) || (gx == gv && gy == gu)) {
                    ok = false;
                    break;
                }
            }
            answer[r] = ok;
            if (ok) {
                for (int p = 0; p < n; p++) {
                    if (group[p] == gv) group[p] = gu;
                }
            }
        }
        return answer;
    }
}
