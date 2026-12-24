class Solution {
    public int findLeastNumOfUniqueInts(int[] arr, int k) {
        HashMap<Integer, Integer> counts = new HashMap<>();
        for (int x : arr) {
            counts.merge(x, 1, Integer::sum);
        }
        for (int removal = 0; removal < k; removal++) {
            int cheapest = 0;
            int fewest = Integer.MAX_VALUE;
            for (Map.Entry<Integer, Integer> entry : counts.entrySet()) {
                if (entry.getValue() < fewest) {
                    cheapest = entry.getKey();
                    fewest = entry.getValue();
                }
            }
            int left = fewest - 1;
            counts.put(cheapest, left);
            if (left == 0) {
                counts.remove(cheapest);
            }
        }
        return counts.size();
    }
}
