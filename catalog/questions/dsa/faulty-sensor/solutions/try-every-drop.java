class Solution {
    public int faultySensor(int[] sensor1, int[] sensor2) {
        boolean one = canBeFaulty(sensor1, sensor2);
        boolean two = canBeFaulty(sensor2, sensor1);
        if (one && !two) return 1;
        if (two && !one) return 2;
        return -1;
    }

    private static boolean canBeFaulty(int[] a, int[] b) {
        // a's last reading can be anything, so only the first m are compared.
        int m = a.length - 1;
        for (int k = 0; k <= m; k++) {
            // Drop b[k] and compare what is left with a.
            int x = 0;
            while (x < m) {
                int kept = x < k ? b[x] : b[x + 1];
                if (a[x] != kept) break;
                x++;
            }
            boolean works = x == m;
            if (works) return true;
        }
        return false;
    }
}
