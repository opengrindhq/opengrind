class Solution {
    public int earliestFinish(int[] landStart, int[] landDuration, int[] waterStart, int[] waterDuration) {
        int landDone = Integer.MAX_VALUE, waterDone = Integer.MAX_VALUE;
        for (int i = 0; i < landStart.length; i++) landDone = Math.min(landDone, landStart[i] + landDuration[i]);
        for (int j = 0; j < waterStart.length; j++) waterDone = Math.min(waterDone, waterStart[j] + waterDuration[j]);
        int landFirst = Integer.MAX_VALUE, waterFirst = Integer.MAX_VALUE;
        for (int j = 0; j < waterStart.length; j++) landFirst = Math.min(landFirst, Math.max(landDone, waterStart[j]) + waterDuration[j]);
        for (int i = 0; i < landStart.length; i++) waterFirst = Math.min(waterFirst, Math.max(waterDone, landStart[i]) + landDuration[i]);
        return Math.min(landFirst, waterFirst);
    }
}
