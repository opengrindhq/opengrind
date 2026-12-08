class Solution {
    public int[] partialSelectionSort(int[] nums, int passes) {
        int[] a = nums.clone();
        for (int k = 0; k < passes; k++) {
            int smallest = k;
            for (int j = k + 1; j < a.length; j++) {
                if (a[j] < a[smallest]) smallest = j;
            }
            int tmp = a[k];
            a[k] = a[smallest];
            a[smallest] = tmp;
        }
        return a;
    }
}
