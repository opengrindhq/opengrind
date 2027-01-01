class Solution {
    public int earliestFinish(int[] landStart, int[] landDuration, int[] waterStart, int[] waterDuration) {
        int landDone = Integer.MAX_VALUE, waterDone = Integer.MAX_VALUE;  // the soonest any ride of each kind can end
        for (int i = 0; i < landStart.length; i++) {
            int begin = landStart[i];
            int end = begin + landDuration[i];
            landDone = Math.min(landDone, end);
        }
        for (int j = 0; j < waterStart.length; j++) {
            int begin = waterStart[j];
            int end = begin + waterDuration[j];
            waterDone = Math.min(waterDone, end);
        }

        int landFirst = Integer.MAX_VALUE, waterFirst = Integer.MAX_VALUE;  // the best finish for each order
        for (int j = 0; j < waterStart.length; j++) {
            int begin = Math.max(landDone, waterStart[j]);
            int end = begin + waterDuration[j];
            landFirst = Math.min(landFirst, end);
        }
        for (int i = 0; i < landStart.length; i++) {
            int begin = Math.max(waterDone, landStart[i]);
            int end = begin + landDuration[i];
            waterFirst = Math.min(waterFirst, end);
        }
        return Math.min(landFirst, waterFirst);
    }
}
