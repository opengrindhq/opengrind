class Solution {
    public int[] findSubarray(int[] arr) {
        int n = arr.length;
        int lo = 0, lowest = arr[0];   // earlier index with the smallest value minus index
        int hi = 0, highest = arr[0];  // earlier index with the largest value plus index
        for (int j = 1; j < n; j++) {
            int minus = arr[j] - j;
            int plus = arr[j] + j;
            // arr[j] - arr[lo] > j - lo + 1 says the same as rise >= 2
            int rise = minus - lowest;
            int fall = highest - plus;
            if (rise >= 2) return new int[]{lo + 1, j + 1};
            if (fall >= 2) return new int[]{hi + 1, j + 1};
            if (minus < lowest) { lo = j; lowest = minus; }
            if (plus > highest) { hi = j; highest = plus; }
        }
        return new int[]{-1, -1};
    }
}
