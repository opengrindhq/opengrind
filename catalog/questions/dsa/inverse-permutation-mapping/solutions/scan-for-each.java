class Solution {
    public int[] findPositions(int[] a, int[] b) {
        int[] result = new int[a.length];
        for (int i = 0; i < a.length; i++) {
            int value = a[i];
            int j = 0;
            while (b[j] != value) j++;
            int position = j + 1;
            result[i] = position;
        }
        return result;
    }
}
