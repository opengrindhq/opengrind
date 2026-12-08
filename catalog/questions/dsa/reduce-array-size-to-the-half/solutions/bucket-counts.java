class Solution {
    public int minSetSize(int[] arr) {
        int half = arr.length / 2;
        Map<Integer, Integer> freq = new HashMap<>();
        for (int x : arr) freq.merge(x, 1, Integer::sum);
        // buckets[c] counts the values that appear exactly c times.
        int[] buckets = new int[arr.length + 1];
        for (int c : freq.values()) buckets[c]++;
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
