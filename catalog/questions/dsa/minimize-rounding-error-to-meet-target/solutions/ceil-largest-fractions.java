class Solution {
    public String minRoundingError(String[] prices, int target) {
        long floorSum = 0;
        int[] fracs = new int[prices.length];
        int m = 0;
        for (String p : prices) {
            int dot = p.indexOf('.');
            long units = Long.parseLong(p.substring(0, dot)) * 1000 + Long.parseLong(p.substring(dot + 1));
            floorSum += units / 1000;
            if (units % 1000 != 0) fracs[m++] = (int) (units % 1000);
        }
        long k = (long) target - floorSum;
        if (k < 0 || k > m) return "-1";
        Arrays.sort(fracs, 0, m);
        long total = 0;
        for (int i = 0; i < m; i++) total += fracs[i];
        for (int i = 0; i < k; i++) total += 1000 - 2L * fracs[m - 1 - i];
        return String.format("%d.%03d", total / 1000, total % 1000);
    }
}
