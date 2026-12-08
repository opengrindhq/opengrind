class Solution {
    public boolean isSubset(int[] arr1, int[] arr2) {
        HashMap<Integer, Integer> counts = new HashMap<>();
        for (int x : arr1) {
            counts.merge(x, 1, Integer::sum);
        }
        for (int x : arr2) {
            int left = counts.getOrDefault(x, 0);
            if (left == 0) {
                return false;
            }
            counts.put(x, left - 1);
        }
        return true;
    }
}
