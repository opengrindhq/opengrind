class Solution {
    public void buildMaxHeap(int[] arr) {
        for (int i = 1; i < arr.length; i++) {
            // arr[0..i-1] is already a max-heap. The value at i joins it at the bottom.
            int j = i;
            while (j > 0) {
                int parent = (j - 1) / 2;
                if (arr[parent] >= arr[j]) break;
                int tmp = arr[parent];
                arr[parent] = arr[j];
                arr[j] = tmp;
                j = parent;
            }
        }
    }
}
