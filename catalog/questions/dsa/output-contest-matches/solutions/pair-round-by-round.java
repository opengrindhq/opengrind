class Solution {
    public String contestBracket(int n) {
        List<String> units = new ArrayList<>();
        for (int team = 1; team <= n; team++) units.add(String.valueOf(team));
        while (units.size() > 1) {
            int m = units.size();
            List<String> matches = new ArrayList<>();
            for (int i = 0; i < m / 2; i++) {
                int j = m - 1 - i;
                String match = "(" + units.get(i) + "," + units.get(j) + ")";
                matches.add(match);
            }
            units = matches;
        }
        return units.get(0);
    }
}
