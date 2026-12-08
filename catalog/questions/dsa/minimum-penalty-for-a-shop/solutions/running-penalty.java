class Solution {
    public int bestClosingTime(String customers) {
        // Closing at hour 0 costs one for each customer. Closing one hour later changes the penalty by
        // +1 for a quiet hour and -1 for an hour with a customer.
        int penalty = 0;
        for (char c : customers.toCharArray()) {
            if (c == 'Y') penalty++;
        }
        int best = penalty, bestHour = 0;
        for (int hour = 1; hour <= customers.length(); hour++) {
            penalty += customers.charAt(hour - 1) == 'N' ? 1 : -1;
            if (penalty < best) {
                best = penalty;
                bestHour = hour;
            }
        }
        return bestHour;
    }
}
