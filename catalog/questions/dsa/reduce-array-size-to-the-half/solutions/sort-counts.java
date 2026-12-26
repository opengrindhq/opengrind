class Solution {
    public int minSetSize(int[] arr) {
        int half = arr.length / 2;
        Map<Integer, Integer> freq = new HashMap<>();
        for (int value : arr) freq.merge(value, 1, Integer::sum);
        List<Integer> counts = new ArrayList<>(freq.values());
        counts.sort(Collections.reverseOrder());
        int removed = 0, chosen = 0;
        for (int count : counts) {
            if (removed >= half) break;
            removed += count;
            chosen++;
        }
        return chosen;
    }
}
