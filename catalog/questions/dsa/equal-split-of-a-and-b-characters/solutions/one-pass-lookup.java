class Solution {
    public int[] equalSplitCuts(String text) {
        int n = text.length();
        int totalA = 0;
        for (int k = 0; k < n; k++) {
            if (text.charAt(k) == 'a') totalA++;
        }
        int halfA = totalA / 2;
        int halfB = (n - totalA) / 2;
        Map<Long, Integer> firstAt = new HashMap<>();  // both counts packed into one key -> the cut
        int bestI = -1, bestJ = -1;
        int pa = 0, pb = 0;
        for (int j = 0; j <= n; j++) {
            if (j > 0) {
                if (text.charAt(j - 1) == 'a') pa++;
                else pb++;
            }
            // Alice's piece ends at j, so these letters must come before her first cut.
            int needA = pa - halfA, needB = pb - halfB;
            if (needA >= 0 && needB >= 0) {
                Integer i = firstAt.get((long) needA * (n + 1) + needB);
                if (i != null && (bestI < 0 || i < bestI || (i == bestI && j < bestJ))) {
                    bestI = i;
                    bestJ = j;
                }
            }
            firstAt.putIfAbsent((long) pa * (n + 1) + pb, j);
        }
        return new int[]{bestI, bestJ};
    }
}
