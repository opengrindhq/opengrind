class Solution {
    public int minDays(int[] bloomDay, int m, int k) {
        if ((long) m * k > bloomDay.length) {
            return -1;
        }
        int day = Integer.MAX_VALUE;
        for (int bloom : bloomDay) {
            day = Math.min(day, bloom);
        }
        while (true) {
            int bouquets = countBouquets(bloomDay, k, day);
            if (bouquets >= m) {
                return day;
            }
            day++;  // by the last bloom day the whole row is in bloom, which is always enough
        }
    }

    private int countBouquets(int[] bloomDay, int k, int day) {
        int bouquets = 0;
        int run = 0;
        for (int bloom : bloomDay) {
            run = bloom <= day ? run + 1 : 0;
            if (run == k) {
                bouquets++;
                run = 0;
            }
        }
        return bouquets;
    }
}
