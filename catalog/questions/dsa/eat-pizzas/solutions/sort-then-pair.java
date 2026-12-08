class Solution {
    public long maxWeight(int[] pizzas) {
        int[] sorted = pizzas.clone();
        Arrays.sort(sorted);
        int n = sorted.length;
        int days = n / 4;
        int oddDays = (days + 1) / 2;
        int evenDays = days / 2;
        long total = 0;
        for (int i = 0; i < oddDays; i++) {
            total += sorted[n - 1 - i];
        }
        // Each even day spends one heavier pizza and gains the next one down.
        for (int j = 0; j < evenDays; j++) {
            total += sorted[n - 1 - (oddDays + 1 + 2 * j)];
        }
        return total;
    }
}
