class Solution {
    public String predictPartyVictory(String senate) {
        String seats = senate;
        while (seats.indexOf('R') >= 0 && seats.indexOf('D') >= 0) {
            int m = seats.length();
            boolean[] banned = new boolean[m];
            for (int i = 0; i < m; i++) {
                if (banned[i]) continue;
                // Ban the nearest opponent after this senator who still has a vote, wrapping round to the start.
                for (int step = 1; step < m; step++) {
                    int j = (i + step) % m;
                    if (!banned[j] && seats.charAt(j) != seats.charAt(i)) {
                        banned[j] = true;
                        break;
                    }
                }
            }
            StringBuilder left = new StringBuilder();
            for (int i = 0; i < m; i++) {
                if (!banned[i]) left.append(seats.charAt(i));
            }
            seats = left.toString();
        }
        return seats.indexOf('R') >= 0 ? "Radiant" : "Dire";
    }
}
