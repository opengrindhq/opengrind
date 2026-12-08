class Solution {
    public int[] relativeSortArray(int[] arr1, int[] arr2) {
        int[] count = new int[1001];
        for (int v : arr1) count[v]++;
        int[] result = new int[arr1.length];
        int k = 0;
        for (int v : arr2) {
            for (int c = 0; c < count[v]; c++) result[k++] = v;
            count[v] = 0;
        }
        for (int v = 0; v <= 1000; v++) {
            for (int c = 0; c < count[v]; c++) result[k++] = v;
        }
        return result;
    }
}
