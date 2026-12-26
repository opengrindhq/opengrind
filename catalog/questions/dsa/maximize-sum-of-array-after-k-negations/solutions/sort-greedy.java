class Solution {
    public int largestSumAfterKNegations(int[] nums, int k) {
        int[] arr = nums.clone();
        Arrays.sort(arr);
        int total = 0;
        for (int x : arr) total += x;
        for (int i = 0; i < arr.length; i++) {
            if (arr[i] < 0 && k > 0) {
                arr[i] = -arr[i];
                k--;
                total += 2 * arr[i];
            }
        }
        // Flips still left mean no negative is left. Two flips of one number cancel.
        int odd = k % 2;
        int smallest = arr[0];
        for (int x : arr) smallest = Math.min(smallest, x);
        int answer = total - 2 * smallest * odd;
        return answer;
    }
}
