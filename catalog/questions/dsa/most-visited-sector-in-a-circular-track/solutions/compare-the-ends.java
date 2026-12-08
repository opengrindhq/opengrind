class Solution {
    public int[] mostVisited(int n, int[] rounds) {
        int start = rounds[0], end = rounds[rounds.length - 1];
        if (start <= end) {
            int[] result = new int[end - start + 1];
            for (int i = 0; i < result.length; i++) result[i] = start + i;
            return result;
        }
        int[] result = new int[end + (n - start + 1)];
        int k = 0;
        for (int s = 1; s <= end; s++) result[k++] = s;
        for (int s = start; s <= n; s++) result[k++] = s;
        return result;
    }
}
