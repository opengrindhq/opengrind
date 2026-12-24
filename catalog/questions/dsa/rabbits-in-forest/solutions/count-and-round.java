class Solution {
    public int numRabbits(int[] answers) {
        Map<Integer, Integer> counts = new HashMap<>();
        for (int reply : answers) {
            int times = counts.getOrDefault(reply, 0) + 1;
            counts.put(reply, times);
        }
        int total = 0;
        for (Map.Entry<Integer, Integer> entry : counts.entrySet()) {
            int a = entry.getKey();
            int count = entry.getValue();
            int size = a + 1; // the rabbit itself and its a others
            int groups = (count + size - 1) / size; // rounded up
            int rabbits = groups * size;
            total += rabbits;
        }
        return total;
    }
}
