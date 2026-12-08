class Solution {
    public int[] numberGame(int[] nums) {
        int[] ordered = nums.clone();
        Arrays.sort(ordered);
        int[] arr = new int[ordered.length];
        for (int i = 0; i < ordered.length; i += 2) {
            arr[i] = ordered[i + 1];
            arr[i + 1] = ordered[i];
        }
        return arr;
    }
}
