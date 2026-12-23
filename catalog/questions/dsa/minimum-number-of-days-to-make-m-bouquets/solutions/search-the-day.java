class Solution {
    public int minDays(int[] bloomDay, int m, int k) {
        if ((long) m * k > bloomDay.length) {
            return -1;
        }
        int low = Integer.MAX_VALUE;
        int high = Integer.MIN_VALUE;
        for (int day : bloomDay) {
            low = Math.min(low, day);
            high = Math.max(high, day);
        }
        while (low < high) {
            int mid = low + (high - low) / 2;
            int bouquets = countBouquets(bloomDay, m, k, mid);
            if (bouquets == m) {
                high = mid;  // every later day has enough too; mid may still be the earliest
            } else {
                low = mid + 1;  // mid is too early, so every earlier day is too
            }
        }
        return low;
    }

    private int countBouquets(int[] bloomDay, int m, int k, int day) {
        int bouquets = 0;
        int run = 0;
        for (int bloom : bloomDay) {
            run = bloom <= day ? run + 1 : 0;
            if (run == k) {
                bouquets++;
                run = 0;
                if (bouquets == m) {
                    break;  // enough: no need to read the rest of the row
                }
            }
        }
        return bouquets;
    }
}
