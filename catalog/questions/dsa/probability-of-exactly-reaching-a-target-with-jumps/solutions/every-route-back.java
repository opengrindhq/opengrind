class Solution {
    private double pr, qr;

    // The chance of ever landing on spot.
    private double chanceAt(int spot) {
        if (spot == 0) return 1.0;
        double byTwo = 0.0;
        double byThree = 0.0;
        if (spot >= 2) {
            double twoBack = chanceAt(spot - 2);
            byTwo = twoBack * pr;
        }
        if (spot >= 3) {
            double threeBack = chanceAt(spot - 3);
            byThree = threeBack * qr;
        }
        double chance = byTwo + byThree;
        return chance;
    }

    public int bootsHelp(int n, int p, int x) {
        pr = p / 100.0;
        qr = (100 - p) / 100.0;
        double limit = x / 100.0;
        double result = chanceAt(n);
        return result > limit ? 1 : 0;
    }
}
