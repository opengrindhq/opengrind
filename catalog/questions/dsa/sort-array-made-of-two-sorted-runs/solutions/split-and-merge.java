class Solution {
    public void sortTwoRuns(int[] arr) {
        int n = arr.length;
        int split = n;
        for (int at = 1; at < n; at++) {
            int previous = arr[at - 1];
            if (arr[at] < previous) {
                split = at;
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
