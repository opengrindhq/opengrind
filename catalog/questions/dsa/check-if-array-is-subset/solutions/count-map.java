class Solution {
    public boolean isSubset(int[] arr1, int[] arr2) {
        HashMap<Integer, Integer> counts = new HashMap<>();
        for (int value : arr1) {
            counts.merge(value, 1, Integer::sum);
        }
        for (int value : arr2) {
            int left = counts.getOrDefault(value, 0);
            if (left == 0) {
                return false;
            }
            counts.put(value, left - 1);
        }
        return true;
    }
}
