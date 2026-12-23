class Solution {
    public int findLengthOfShortestSubarray(int[] arr) {
        int n = arr.length;
        int best = n;  // removing everything always works
        for (int left = 0; left <= n; left++) {
            int shortest = n;  // the shortest block starting at left that works
            for (int right = left; right <= n; right++) {
                // Cut out arr[left..right-1] and check what is left.
                int[] rest = new int[left + n - right];
                System.arraycopy(arr, 0, rest, 0, left);
                System.arraycopy(arr, right, rest, left, n - right);
                if (inOrder(rest)) shortest = Math.min(shortest, right - left);
            }
            best = Math.min(best, shortest);
        }
        return best;
    }

    private boolean inOrder(int[] rest) {
        for (int i = 0; i + 1 < rest.length; i++) {
            if (rest[i] > rest[i + 1]) return false;
        }
        return true;
    }
}
