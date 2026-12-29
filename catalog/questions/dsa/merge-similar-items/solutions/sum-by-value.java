class Solution {
    public int[][] mergeSimilarItems(int[][] items1, int[][] items2) {
        List<int[]> items = new ArrayList<>(Arrays.asList(items1));
        items.addAll(Arrays.asList(items2));
        TreeMap<Integer, Integer> totals = new TreeMap<>();  // keeps its values in increasing order
        for (int[] item : items) {
            int value = item[0], weight = item[1];
            int before = totals.getOrDefault(value, 0);
            int total = before + weight;
            totals.put(value, total);
        }
        List<int[]> result = new ArrayList<>();
        for (int key : totals.keySet()) {
            int kept = totals.get(key);
            result.add(new int[] {key, kept});
        }
        return result.toArray(new int[0][]);
    }
}
