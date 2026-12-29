class Solution {
    public int brightestPosition(int[] positions, int[] ranges) {
        int n = positions.length;
        int[] firsts = new int[n], lasts = new int[n];
        for (int i = 0; i < n; i++) {
            firsts[i] = positions[i] - ranges[i];
            lasts[i] = positions[i] + ranges[i];
        }
        int best = 0, answer = 0;
        for (int spot : firsts) {
            int count = 0;
            for (int i = 0; i < n; i++) {
                if (firsts[i] <= spot && spot <= lasts[i]) count++; // both ends are lit
            }
            if (count > best || (count == best && spot < answer)) {
                best = count;
                answer = spot;
            }
        }
        return answer;
    }
}
