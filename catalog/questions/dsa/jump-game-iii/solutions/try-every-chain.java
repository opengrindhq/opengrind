class Solution {
    private int[] arr;

    public boolean canReach(int[] arr, int start) {
        this.arr = arr;
        // A shortest chain never stands on a cell twice, so n - 1 jumps are enough.
        return follow(start, arr.length - 1);
    }

    private boolean follow(int i, int jumpsLeft) {
        if (arr[i] == 0) return true;
        if (jumpsLeft == 0) return false;
        for (int jump : new int[]{arr[i], -arr[i]}) {
            int j = i + jump;
            if (j >= 0 && j < arr.length && follow(j, jumpsLeft - 1)) return true;
        }
        return false;
    }
}
