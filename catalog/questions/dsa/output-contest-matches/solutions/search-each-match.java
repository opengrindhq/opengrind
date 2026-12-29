class Solution {
    public String contestBracket(int n) {
        List<String> units = new ArrayList<>();
        List<Integer> strongest = new ArrayList<>();
        for (int team = 1; team <= n; team++) {
            units.add(String.valueOf(team));
            strongest.add(team);
        }
        while (units.size() > 1) {
            int m = units.size();
            boolean[] taken = new boolean[m];
            List<String> matches = new ArrayList<>();
            List<Integer> leaders = new ArrayList<>();
            for (int i = 0; i < m / 2; i++) {
                // Read the whole list for the strongest and the weakest unit not taken yet.
                int best = -1;
                int worst = -1;
                for (int k = 0; k < m; k++) {
                    if (taken[k]) continue;
                    if (best == -1 || strongest.get(k) < strongest.get(best)) best = k;
                    if (worst == -1 || strongest.get(k) > strongest.get(worst)) worst = k;
                }
                taken[best] = true;
                taken[worst] = true;
                String match = "(" + units.get(best) + "," + units.get(worst) + ")";
                matches.add(match);
                leaders.add(strongest.get(best));
            }
            units = matches;
            strongest = leaders;
        }
        return units.get(0);
    }
}
