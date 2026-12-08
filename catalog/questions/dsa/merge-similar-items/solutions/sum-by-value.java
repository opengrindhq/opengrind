class Solution {
    public int[][] mergeSimilarItems(int[][] items1, int[][] items2) {
        TreeMap<Integer, Integer> totals = new TreeMap<>();
        for (int[] item : items1) {
            totals.merge(item[0], item[1], Integer::sum);
        }
        for (int[] item : items2) {
            totals.merge(item[0], item[1], Integer::sum);
        }
        int[][] result = new int[totals.size()][2];
        int i = 0;
        for (Map.Entry<Integer, Integer> entry : totals.entrySet()) {
            result[i][0] = entry.getKey();
            result[i][1] = entry.getValue();
            i++;
        }
        return result;
    }
}
