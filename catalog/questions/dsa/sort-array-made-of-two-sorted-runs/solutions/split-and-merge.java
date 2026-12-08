class Solution {
    public void sortTwoRuns(int[] arr) {
        int n = arr.length;
        int split = n;
        for (int i = 1; i < n; i++) {
            if (arr[i] < arr[i - 1]) {
                split = i;
                break;
            }
        }
        int[] first = Arrays.copyOfRange(arr, 0, split);
        int[] second = Arrays.copyOfRange(arr, split, n);
        int i = 0, j = 0, k = 0;
        while (i < first.length && j < second.length) {
            if (first[i] <= second[j]) arr[k++] = first[i++];
            else arr[k++] = second[j++];
        }
        while (i < first.length) arr[k++] = first[i++];
        while (j < second.length) arr[k++] = second[j++];
    }
}
