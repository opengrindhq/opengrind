class Solution {
    public int[] distinctCounts(int[] arr, int k) {
        Map<Integer, Integer> counts = new HashMap<>();
        for (int i = 0; i < k; i++) counts.merge(arr[i], 1, Integer::sum);
        int[] result = new int[arr.length - k + 1];
        result[0] = counts.size();
        for (int i = k; i < arr.length; i++) {
            int out = arr[i - k];
            if (counts.merge(out, -1, Integer::sum) == 0) counts.remove(out);
            counts.merge(arr[i], 1, Integer::sum);
            result[i - k + 1] = counts.size();
        }
        return result;
    }
}
