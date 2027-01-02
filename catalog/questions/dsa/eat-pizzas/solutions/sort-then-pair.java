class Solution {
    public long maxWeight(int[] pizzas) {
        int n = pizzas.length;
        int[] sorted = pizzas.clone();
        Arrays.sort(sorted);
        int[] ranked = new int[n]; // heaviest first
        for (int i = 0; i < n; i++) {
            ranked[i] = sorted[n - 1 - i];
        }
        int days = n / 4;
        int oddDays = (days + 1) / 2;
        int top = 0; // the heaviest pizza not yet used
        long total = 0;
        // Plan all the odd days, then all the even days.
        for (int day = 0; day < days; day++) {
            if (day >= oddDays) {
                top++; // an even day spends one pizza above its gain
            }
            int gain = ranked[top];
            top++;
            total += gain;
        }
        return total;
    }
}
