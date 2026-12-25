class Solution {
    private int[] countValues(int[] arr1) {
        int largest = 0;
        for (int v : arr1) largest = Math.max(largest, v);
        int[] count = new int[largest + 1];  // one counter for each value from 0 to the largest
        for (int v : arr1) count[v]++;
        return count;
    }

    public int[] relativeSortArray(int[] arr1, int[] arr2) {
        int[] left = countValues(arr1);  // left[v]: copies of v that the walk along arr2 has not written
        int[] result = new int[arr1.length];
        int k = 0;
        for (int v : arr2) {
            int copies = left[v];
            for (int c = 0; c < copies; c++) result[k++] = v;
            left[v] = 0;  // written, so the last walk passes over it
        }
        for (int v = 0; v < left.length; v++) {
            int copies = left[v];  // 0 for a value arr2 used up or arr1 never had
            for (int c = 0; c < copies; c++) result[k++] = v;
        }
        return result;
    }
}
