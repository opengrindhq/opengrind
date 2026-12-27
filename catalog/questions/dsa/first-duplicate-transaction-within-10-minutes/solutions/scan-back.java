class Solution {
    public String firstDuplicateWithin(int[] ids, int[] times) {
        for (int j = 0; j < ids.length; j++) {
            for (int i = 0; i < j; i++) {
                int gap = times[j] - times[i];
                boolean repeat = ids[i] == ids[j] && gap <= 10;
                if (repeat) {
                    return String.valueOf(ids[j]);
                }
            }
        }
        return "NONE";
    }
}
