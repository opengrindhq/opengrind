class Solution {
    public int digArtifacts(int n, int[][] artifacts, int[][] dig) {
        Set<Integer> dug = new HashSet<>();
        for (int[] d : dig) dug.add(d[0] * n + d[1]);
        int count = 0;
        for (int[] a : artifacts) {
            boolean all = true;
            for (int r = a[0]; r <= a[2] && all; r++)
                for (int c = a[1]; c <= a[3] && all; c++)
                    if (!dug.contains(r * n + c)) all = false;
            if (all) count++;
        }
        return count;
    }
}
