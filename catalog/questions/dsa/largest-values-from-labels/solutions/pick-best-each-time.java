class Solution {
    public int largestValsFromLabels(int[] values, int[] labels, int numWanted, int useLimit) {
        List<Integer> allowed = new ArrayList<>();
        for (int i = 0; i < values.length; i++) {
            allowed.add(i);
        }
        Map<Integer, Integer> used = new HashMap<>();
        int total = 0;
        int picked = 0;
        while (!allowed.isEmpty() && picked < numWanted) {
            int at = 0;
            for (int k = 1; k < allowed.size(); k++) {
                if (values[allowed.get(k)] > values[allowed.get(at)]) {
                    at = k;
                }
            }
            int best = allowed.remove(at);
            int value = values[best];
            int label = labels[best];
            int count = used.getOrDefault(label, 0) + 1;
            used.put(label, count);
            total += value;
            picked++;
            if (count == useLimit) {
                allowed.removeIf(i -> labels[i] == label);
            }
        }
        return total;
    }
}
