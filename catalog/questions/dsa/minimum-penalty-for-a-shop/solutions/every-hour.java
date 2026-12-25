class Solution {
    public int bestClosingTime(String customers) {
        int n = customers.length();
        int best = n + 1, bestHour = 0;  // n + 1 is more than any closing hour can cost
        for (int hour = 0; hour <= n; hour++) {
            int idle = 0;        // open hours with no customer
            int turnedAway = 0;  // closed hours with a customer
            for (int i = 0; i < n; i++) {
                if (i < hour && customers.charAt(i) == 'N') idle++;
                else if (i >= hour && customers.charAt(i) == 'Y') turnedAway++;
            }
            int penalty = idle + turnedAway;
            if (penalty < best) {
                best = penalty;
                bestHour = hour;
            }
        }
        return bestHour;
    }
}
