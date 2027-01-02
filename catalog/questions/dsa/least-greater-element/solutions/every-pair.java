class Solution {
    public int[] leastGreaterElement(int[] arr) {
        int n = arr.length;
        int[] result = new int[n];
        Arrays.fill(result, -1);
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                int later = arr[j];
                if (later > arr[i] && (result[i] == -1 || later < result[i])) {
                    result[i] = later;
                }
            }
        }
        return result;
    }
}
