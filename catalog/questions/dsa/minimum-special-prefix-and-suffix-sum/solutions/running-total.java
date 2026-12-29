class Solution {
    public int minSpecialSum(int[] arr) {
        int total = 0;
        for (int x : arr) total += x;
        int first = 0;
        int best = Integer.MAX_VALUE;
        for (int i = 0; i < arr.length; i++) {
            int x = arr[i];
            // first still holds the sum before i, so the rest of the total is the part from i onward.
            int second = total - first;
            first += x;
            int special = first + second;
            best = Math.min(best, special);
        }
        return best;
    }
}
