class Solution {
    public int[] pivotArray(int[] nums, int pivot) {
        List<Integer> smaller = new ArrayList<>();
        List<Integer> equal = new ArrayList<>();
        List<Integer> larger = new ArrayList<>();
        for (int x : nums) {
            if (x < pivot) {
                smaller.add(x);
            } else if (x == pivot) {
                equal.add(x);
            } else {
                larger.add(x);
            }
        }
        int[] result = new int[nums.length];
        int k = 0;
        for (List<Integer> group : List.of(smaller, equal, larger)) {
            for (int x : group) {
                result[k++] = x;
            }
        }
        return result;
    }
}
