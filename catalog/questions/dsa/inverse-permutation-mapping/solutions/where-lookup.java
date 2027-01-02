class Solution {
    public int[] findPositions(int[] a, int[] b) {
        int n = b.length;
        int[] where = new int[n + 1];
        for (int j = 0; j < n; j++) {
            int value = b[j];
            int position = j + 1;
            where[value] = position;
        }
        int[] result = new int[a.length];
        for (int i = 0; i < a.length; i++) {
            int wanted = a[i];
            int answer = where[wanted];
            result[i] = answer;
        }
        return result;
    }
}
