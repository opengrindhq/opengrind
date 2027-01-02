class Solution {
    public int earliestFinish(int[] landStart, int[] landDuration, int[] waterStart, int[] waterDuration) {
        int landDone = Integer.MAX_VALUE, waterDone = Integer.MAX_VALUE;  // the soonest any ride of each kind can end
        for (int i = 0; i < landStart.length; i++) {
            int landOpen = landStart[i];
            int landEnd = landOpen + landDuration[i];
            landDone = Math.min(landDone, landEnd);
        }
        for (int j = 0; j < waterStart.length; j++) {
            int waterOpen = waterStart[j];
            int waterEnd = waterOpen + waterDuration[j];
            waterDone = Math.min(waterDone, waterEnd);
        }

        int landFirst = Integer.MAX_VALUE, waterFirst = Integer.MAX_VALUE;  // the best finish for each order
        for (int j = 0; j < waterStart.length; j++) {
            int waterBegin = Math.max(landDone, waterStart[j]);
            int waterFinish = waterBegin + waterDuration[j];
            landFirst = Math.min(landFirst, waterFinish);
        }
        for (int i = 0; i < landStart.length; i++) {
            int landBegin = Math.max(waterDone, landStart[i]);
            int landFinish = landBegin + landDuration[i];
            waterFirst = Math.min(waterFirst, landFinish);
        }
        return Math.min(landFirst, waterFirst);
    }
}
