class Solution {
    public char winningTeam(char[] outcomes) {
        int games = outcomes.length;
        boolean[] cancelled = new boolean[games];
        for (int i = 0; i < games; i++) {
            char outcome = outcomes[i];
            int partner = 0;
            if (outcome == 'A') {
                // Find the first win of Team B that is not cancelled yet.
                while (partner < games && (outcomes[partner] == 'A' || cancelled[partner])) partner++;
                if (partner == games) return 'A';
                cancelled[partner] = true;
            }
        }
        return 'B';
    }
}
