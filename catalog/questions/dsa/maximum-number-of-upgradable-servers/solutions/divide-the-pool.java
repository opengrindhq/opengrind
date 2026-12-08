class Solution {
    public int[] maxUpgrades(int[] count, int[] upgrade, int[] sell, int[] money) {
        int[] result = new int[count.length];
        for (int i = 0; i < count.length; i++) {
            long c = count[i], u = upgrade[i], s = sell[i], m = money[i];
            // Upgrading x servers and selling the other c - x needs x * (u + s) <= m + c * s.
            result[i] = (int) Math.min(c, (m + c * s) / (u + s));
        }
        return result;
    }
}
