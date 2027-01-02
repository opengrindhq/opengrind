class Solution {
    public int minRemovals(int[] arr) {
        int removals = 0;
        for (int i = 0; i < arr.length; i++) {
            boolean extra = false;
            for (int j = 0; j < i; j++) {
                if (arr[j] == arr[i]) { // an earlier copy already stays
                    extra = true;
                    break;
                }
            }
            if (extra) {
                removals++;
            }
        }
        return removals;
    }
}
