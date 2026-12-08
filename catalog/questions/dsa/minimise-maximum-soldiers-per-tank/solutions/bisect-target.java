class Solution {
    public double minMaxRatio(int[] soldiers, int tanks) {
        double lo = 0, hi = 0;
        for (int s : soldiers) hi = Math.max(hi, s);
        for (int iter = 0; iter < 100; iter++) {
            double mid = (lo + hi) / 2;
            long need = 0;
            for (int s : soldiers) need += (long) Math.ceil(s / mid);
            if (need <= tanks) hi = mid; else lo = mid;
        }
        return hi;
    }
}
