class Solution {
    public int bestClosingTime(String customers) {
        int turnedAway = 0;  // closing at hour 0 turns every customer away
        for (int i = 0; i < customers.length(); i++) {
            if (customers.charAt(i) == 'Y') turnedAway++;
        }
        int penalty = turnedAway;
        int best = penalty, bestHour = 0;
        for (int hour = 1; hour <= customers.length(); hour++) {
            // Closing at `hour` instead of one hour earlier opens one more hour, and c says who came in it:
            // nobody costs 1 more, a customer costs 1 less.
            char c = customers.charAt(hour - 1);
            penalty += c == 'N' ? 1 : -1;
            if (penalty < best) {  // strictly lower, so a tie keeps the earlier hour
                best = penalty;
                bestHour = hour;
            }
        }
        return bestHour;
    }
}
