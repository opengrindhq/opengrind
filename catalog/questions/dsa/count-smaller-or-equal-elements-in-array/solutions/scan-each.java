class Solution {
    public int[] countSmallerOrEqual(int[] a, int[] b) {
        int[] result = new int[a.length];
        for (int i = 0; i < a.length; i++) {
            int x = a[i];
            int count = 0;
            for (int value : b) {
                if (value <= x) {
                    count++;
                }
            }
            result[i] = count;
        }
        return result;
    }
}
