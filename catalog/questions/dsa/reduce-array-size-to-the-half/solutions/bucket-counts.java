class Solution {
    public int minSetSize(int[] arr) {
        int half = arr.length / 2;
        Map<Integer, Integer> freq = new HashMap<>();
        for (int value : arr) freq.merge(value, 1, Integer::sum);
        // buckets[c] is how many values appear exactly c times.
        int[] buckets = new int[arr.length + 1];
        for (int count : freq.values()) buckets[count]++;
        int removed = 0, chosen = 0;
        for (int count = arr.length; count >= 1; count--) {
            for (int t = 0; t < buckets[count]; t++) {
                if (removed >= half) return chosen;
                removed += count;
                chosen++;
            }
        }
        return chosen;
    }
}
