class Solution {
    public int getMoneyAmount(int n) {
        return cost(1, n);
    }

    private int cost(int lo, int hi) {
        if (lo == hi) return 0;  // one number left: the guess is right, and free
        int cheapest = Integer.MAX_VALUE;
        for (int x = lo; x <= hi; x++) {
            int below = x > lo ? cost(lo, x - 1) : 0;
            int above = x < hi ? cost(x + 1, hi) : 0;
            int worst = x + Math.max(below, above);  // the number may be on the dearer side
            cheapest = Math.min(cheapest, worst);
        }
        return cheapest;
    }
}
