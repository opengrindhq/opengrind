class Solution {
    public void mergeInPlace(int[] first, int[] second) {
        int n = first.length, m = second.length;
        int gap = (n + m + 1) / 2;
        while (gap > 0) {
            for (int i = 0; i + gap < n + m; i++) {
                int j = i + gap;
                // Positions n and up live in second, at position - n.
                int a = i < n ? first[i] : second[i - n];
                int b = j < n ? first[j] : second[j - n];
                if (a > b) {
                    if (i < n) first[i] = b; else second[i - n] = b;
                    if (j < n) first[j] = a; else second[j - n] = a;
                }
            }
            gap = (gap == 1) ? 0 : (gap + 1) / 2;
        }
    }
}
