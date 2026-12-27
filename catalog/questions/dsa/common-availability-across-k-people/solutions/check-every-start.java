class Solution {
    public boolean commonFreeTime(int[][] people) {
        int k = people.length;
        List<Integer> starts = new ArrayList<>();
        for (int[] flat : people) {
            for (int i = 0; i < flat.length; i += 2) starts.add(flat[i]);
        }
        for (int moment : starts) {
            int free = 0;
            for (int[] flat : people) {
                for (int i = 0; i < flat.length; i += 2) {
                    if (flat[i] <= moment && moment <= flat[i + 1]) {
                        // One stretch is enough: a person counts once.
                        free++;
                        break;
                    }
                }
            }
            if (free == k) return true;
        }
        return false;
    }
}
