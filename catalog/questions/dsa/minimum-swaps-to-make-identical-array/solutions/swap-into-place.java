class Solution {
    public int minSwaps(int[] a, int[] b) {
        int[] now = b.clone();
        int swaps = 0;
        for (int i = 0; i < a.length; i++) {
            if (now[i] != a[i]) {
                int j = i;
                while (now[j] != a[i]) j++;
                now[j] = now[i];
                now[i] = a[i];
                swaps++;
            }
        }
        return swaps;
    }
}
