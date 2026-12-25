class Solution {
    public int lenLongestFibSubseq(int[] arr) {
        int n = arr.length;
        int best = 0;
        for (int i = 0; i < n - 1; i++) {
            for (int j = i + 1; j < n; j++) {
                int a = arr[i], b = arr[j], last = j, length = 2;
                while (true) {
                    int want = a + b;
                    int k = last + 1;
                    while (k < n && arr[k] < want) k++;
                    if (k == n || arr[k] != want) break;
                    length++;
                    last = k;
                    a = b;
                    b = want;
                }
                if (length >= 3) best = Math.max(best, length);
            }
        }
        return best;
    }
}
