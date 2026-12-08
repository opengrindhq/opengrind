class Solution {
    public int[] pancakeSort(int[] arr) {
        int[] cur = arr.clone();
        int[] flips = new int[2 * cur.length];
        int count = 0;
        for (int size = cur.length; size >= 2; size--) {
            int i = 0;
            while (cur[i] != size) i++;
            if (i == size - 1) continue;
            if (i > 0) {
                for (int l = 0, r = i; l < r; l++, r--) {
                    int t = cur[l];
                    cur[l] = cur[r];
                    cur[r] = t;
                }
                flips[count++] = i + 1;
            }
            for (int l = 0, r = size - 1; l < r; l++, r--) {
                int t = cur[l];
                cur[l] = cur[r];
                cur[r] = t;
            }
            flips[count++] = size;
        }
        return Arrays.copyOf(flips, count);
    }
}
