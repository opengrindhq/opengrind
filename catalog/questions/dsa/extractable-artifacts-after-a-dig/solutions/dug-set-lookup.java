class Solution {
    public int digArtifacts(int n, int[][] artifacts, int[][] dig) {
        Set<Integer> dug = new HashSet<>();
        for (int[] d : dig) dug.add(d[0] * n + d[1]);
        int count = 0;
        for (int[] a : artifacts) {
            boolean whole = true;
            for (int r = a[0]; r <= a[2] && whole; r++)
                for (int c = a[1]; c <= a[3] && whole; c++)
                    if (!dug.contains(r * n + c)) whole = false;
            if (whole) count++;
        }
        return count;
    }
}
