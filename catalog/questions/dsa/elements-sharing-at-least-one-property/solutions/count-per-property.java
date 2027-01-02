class Solution {
    public int[] sharedPropertyIds(int[][] elements) {
        List<Map<Integer, Integer>> counts = new ArrayList<>();
        for (int p = 0; p < 3; p++) counts.add(new HashMap<>());
        for (int[] row : elements) {
            for (int p = 0; p < 3; p++) counts.get(p).merge(row[p + 1], 1, Integer::sum);
        }
        List<Integer> result = new ArrayList<>();
        for (int[] row : elements) {
            for (int p = 0; p < 3; p++) {
                int count = counts.get(p).get(row[p + 1]);
                if (count > 1) {
                    result.add(row[0]);
                    break;
                }
            }
        }
        Collections.sort(result);
        int[] out = new int[result.size()];
        for (int i = 0; i < out.length; i++) out[i] = result.get(i);
        return out;
    }
}
