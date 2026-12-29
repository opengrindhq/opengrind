class Solution {
    public int[][] mergeSimilarItems(int[][] items1, int[][] items2) {
        List<int[]> items = new ArrayList<>(Arrays.asList(items1));
        items.addAll(Arrays.asList(items2));
        List<int[]> merged = new ArrayList<>();
        for (int[] item : items) {
            int value = item[0], weight = item[1];
            int place = 0;
            while (place < merged.size() && merged.get(place)[0] != value) {
                place++;
            }
            if (place == merged.size()) {
                merged.add(new int[] {value, 0});
            }
            merged.get(place)[1] += weight;
        }
        merged.sort((a, b) -> Integer.compare(a[0], b[0]));
        return merged.toArray(new int[0][]);
    }
}
