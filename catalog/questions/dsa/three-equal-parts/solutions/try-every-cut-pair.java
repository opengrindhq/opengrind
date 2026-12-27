class Solution {
    // The binary number read from arr[lo] up to, but not including, arr[hi], as its digits without the
    // zeros in front. Two such texts are equal exactly when the numbers are.
    private String value(int[] arr, int lo, int hi) {
        while (lo < hi && arr[lo] == 0) lo++;
        StringBuilder digits = new StringBuilder();
        for (int at = lo; at < hi; at++) digits.append(arr[at]);
        return digits.toString();
    }

    public int[] threeEqualParts(int[] arr) {
        int n = arr.length;
        for (int i = 0; i < n - 2; i++) {
            String first = value(arr, 0, i + 1);
            for (int j = i + 2; j < n; j++) {
                String second = value(arr, i + 1, j);
                String third = value(arr, j, n);
                if (first.equals(second) && second.equals(third)) return new int[] {i, j};
            }
        }
        return new int[] {-1, -1};
    }
}
