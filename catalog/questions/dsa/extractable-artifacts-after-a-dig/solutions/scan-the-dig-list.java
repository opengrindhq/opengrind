class Solution {
    public int digArtifacts(int n, int[][] artifacts, int[][] dig) {
        int count = 0;
        for (int[] a : artifacts) {
            boolean whole = true;
            for (int r = a[0]; r <= a[2] && whole; r++) {
                for (int c = a[1]; c <= a[3] && whole; c++) {
                    boolean found = false;
                    for (int j = 0; j < dig.length && !found; j++)
                        if (dig[j][0] == r && dig[j][1] == c) found = true;
                    if (!found) whole = false;
                }
            }
            if (whole) count++;
        }
        return count;
    }
}
