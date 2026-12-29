class Solution {
    public String minRoundingError(String[] prices, int target) {
        // Count in thousandths, so every error is a whole number.
        long floorSum = 0;
        int[] fracs = new int[prices.length];
        int count = 0;
        for (String p : prices) {
            int dot = p.indexOf('.');
            long units = Long.parseLong(p.substring(0, dot)) * 1000 + Long.parseLong(p.substring(dot + 1));
            long floor = units / 1000;
            int frac = (int) (units % 1000);
            floorSum += floor;
            if (frac != 0) fracs[count++] = frac;
        }
        // Each price that goes up instead of down adds 1 to the sum, so exactly k must go up.
        long k = (long) target - floorSum;
        if (k < 0 || k > count) return "-1";
        Arrays.sort(fracs, 0, count);
        long total = 0;
        for (int i = 0; i < count; i++) total += fracs[i];
        for (int i = 0; i < k; i++) {
            // The array is sorted upwards, so read it from the end to take the largest first.
            int down = fracs[count - 1 - i];
            int up = 1000 - down;
            // Going up swaps the error of going down for the error of going up.
            total += up - down;
        }
        return String.format("%d.%03d", total / 1000, total % 1000);
    }
}
