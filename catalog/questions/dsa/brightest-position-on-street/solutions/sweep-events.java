class Solution {
    public int brightestPosition(int[] positions, int[] ranges) {
        TreeMap<Integer, Integer> changes = new TreeMap<>();
        for (int i = 0; i < positions.length; i++) {
            changes.merge(positions[i] - ranges[i], 1, Integer::sum);
            changes.merge(positions[i] + ranges[i] + 1, -1, Integer::sum);
        }
        int count = 0, best = -1, answer = 0;
        for (Map.Entry<Integer, Integer> e : changes.entrySet()) {
            count += e.getValue();
            if (count > best) {
                best = count;
                answer = e.getKey();
            }
        }
        return answer;
    }
}
