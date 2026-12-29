class Solution {
    public int brightestPosition(int[] positions, int[] ranges) {
        TreeMap<Integer, Integer> changes = new TreeMap<>();
        for (int i = 0; i < positions.length; i++) {
            int first = positions[i] - ranges[i];
            int dark = positions[i] + ranges[i] + 1; // the last lit spot still counts, so go one past it
            changes.merge(first, 1, Integer::sum);
            changes.merge(dark, -1, Integer::sum);
        }
        int count = 0, best = -1, answer = 0;
        for (int x : changes.keySet()) {
            int change = changes.get(x);
            count += change;
            if (count > best) { // a tie keeps the smaller spot
                best = count;
                answer = x;
            }
        }
        return answer;
    }
}
