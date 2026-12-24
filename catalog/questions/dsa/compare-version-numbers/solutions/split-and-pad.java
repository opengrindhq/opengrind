class Solution {
    public int compareVersion(String version1, String version2) {
        String[] parts1 = version1.split("\\.");
        String[] parts2 = version2.split("\\.");
        int size = Math.max(parts1.length, parts2.length);
        // A new array starts as all zeros, so the shorter version is already padded.
        long[] a = new long[size];
        long[] b = new long[size];
        for (int k = 0; k < parts1.length; k++) {
            a[k] = Long.parseLong(parts1[k]);
        }
        for (int k = 0; k < parts2.length; k++) {
            b[k] = Long.parseLong(parts2[k]);
        }
        for (int k = 0; k < size; k++) {
            long x = a[k], y = b[k];
            if (x != y) {
                return x < y ? -1 : 1;
            }
        }
        return 0;
    }
}
