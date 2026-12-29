class Solution {
    public int[] partialSelectionSort(int[] nums, int passes) {
        int[] a = nums.clone();
        for (int k = 0; k < passes; k++) {
            // Walk 1: the smallest value from position k onward.
            int least = a[k];
            for (int j = k + 1; j < a.length; j++) {
                if (a[j] < least) least = a[j];
            }
            // Walk 2: the first position from k onward that holds it.
            int place = k;
            while (a[place] != least) place++;
            int tmp = a[k];
            a[k] = a[place];
            a[place] = tmp;
        }
        return a;
    }
}
