class Solution {
    public int faultySensor(int[] sensor1, int[] sensor2) {
        boolean one = canBeFaulty(sensor1, sensor2);
        boolean two = canBeFaulty(sensor2, sensor1);
        if (one && !two) return 1;
        if (two && !one) return 2;
        return -1;
    }

    private static boolean canBeFaulty(int[] a, int[] b) {
        int n = a.length;
        // The latest place a could have dropped a reading: where the lists first differ.
        int first = n;
        for (int i = 0; i < n; i++) {
            int x = a[i], y = b[i];
            if (x != y) {
                first = i;
                break;
            }
        }
        // The earliest place: a[j] == b[j + 1] for every j from t to n - 2.
        int t = n - 1;
        while (t > 0) {
            int j = t - 1;
            int p = a[j], q = b[t];
            if (p != q) break;
            t = j;
        }
        boolean fits = t <= first;
        return fits;
    }
}
