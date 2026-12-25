class Solution {
    public int[] distinctCounts(int[] arr, int k) {
        Map<Integer, Integer> counts = new HashMap<>(); // each value in the window -> how many copies are inside
        for (int i = 0; i < k; i++) {
            int joining = arr[i];
            counts.merge(joining, 1, Integer::sum);
        }
        int[] result = new int[arr.length - k + 1];
        result[0] = counts.size();
        for (int i = k; i < arr.length; i++) {
            int leaving = arr[i - k];
            if (counts.merge(leaving, -1, Integer::sum) == 0) counts.remove(leaving); // the last copy left
            int joining = arr[i];
            counts.merge(joining, 1, Integer::sum);
            result[i - k + 1] = counts.size();
        }
        return result;
    }
}
