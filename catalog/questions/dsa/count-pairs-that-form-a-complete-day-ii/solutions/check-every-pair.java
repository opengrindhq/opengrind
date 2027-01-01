class Solution {
    public long countCompleteDayPairs(int[] hours) {
        long pairs = 0;
        for (int i = 0; i < hours.length - 1; i++) {
            for (int j = i + 1; j < hours.length; j++) {
                long combined = (long) hours[i] + hours[j];
                int over = (int) (combined % 24);  // hours past the last whole day
                if (over == 0) pairs++;
            }
        }
        return pairs;
    }
}
