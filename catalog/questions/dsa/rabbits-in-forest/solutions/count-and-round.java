class Solution {
    public int numRabbits(int[] answers) {
        Map<Integer, Integer> counts = new HashMap<>();
        for (int a : answers) counts.merge(a, 1, Integer::sum);
        int total = 0;
        for (Map.Entry<Integer, Integer> entry : counts.entrySet()) {
            int size = entry.getKey() + 1;
            int c = entry.getValue();
            int groups = (c + size - 1) / size;
            total += groups * size;
        }
        return total;
    }
}
