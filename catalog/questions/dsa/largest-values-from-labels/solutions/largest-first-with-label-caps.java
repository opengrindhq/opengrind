class Solution {
    public int largestValsFromLabels(int[] values, int[] labels, int numWanted, int useLimit) {
        Integer[] order = new Integer[values.length];
        for (int i = 0; i < values.length; i++) {
            order[i] = i;
        }
        Arrays.sort(order, (a, b) -> values[b] - values[a]);
        Map<Integer, Integer> used = new HashMap<>();
        int total = 0;
        int picked = 0;
        for (int i = 0; i < order.length && picked < numWanted; i++) {
            int value = values[order[i]];
            int label = labels[order[i]];
            int count = used.getOrDefault(label, 0);
            if (count < useLimit) {
                used.put(label, count + 1);
                total += value;
                picked++;
            }
        }
        return total;
    }
}
