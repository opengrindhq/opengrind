class Solution {
    public int maxTurbulenceSize(int[] arr) {
        int best = 1, up = 1, down = 1;  // longest valid runs ending here: last step rose / fell
        for (int i = 1; i < arr.length; i++) {
            if (arr[i - 1] < arr[i]) {
                int nextUp = down + 1;
                down = 1;
                up = nextUp;
            } else if (arr[i - 1] > arr[i]) {
                int nextDown = up + 1;
                up = 1;
                down = nextDown;
            } else {
                up = 1;
                down = 1;
            }
            best = Math.max(best, Math.max(up, down));
        }
        return best;
    }
}
