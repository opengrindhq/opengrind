class Solution {
    public int earliestFinish(int[] landStart, int[] landDuration, int[] waterStart, int[] waterDuration) {
        int best = Integer.MAX_VALUE;
        for (int i = 0; i < landStart.length; i++) {
            int landEnd = landStart[i] + landDuration[i];
            for (int j = 0; j < waterStart.length; j++) {
                int waterEnd = waterStart[j] + waterDuration[j];
                int waterBegin = Math.max(landEnd, waterStart[j]);
                int landFirst = waterBegin + waterDuration[j];
                int landBegin = Math.max(waterEnd, landStart[i]);
                int waterFirst = landBegin + landDuration[i];
                best = Math.min(best, Math.min(landFirst, waterFirst));
            }
        }
        return best;
    }
}
