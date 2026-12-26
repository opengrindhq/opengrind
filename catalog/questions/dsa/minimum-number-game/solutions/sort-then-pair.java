class Solution {
    public int[] numberGame(int[] nums) {
        int[] ordered = nums.clone();
        Arrays.sort(ordered);
        int[] arr = new int[ordered.length];
        for (int i = 0; i < ordered.length; i += 2) {
            int alice = ordered[i];
            int bob = ordered[i + 1];
            arr[i] = bob;
            arr[i + 1] = alice;
        }
        return arr;
    }
}
