class Solution {
    public String contestBracket(int n) {
        List<String> teams = new ArrayList<>();
        for (int i = 1; i <= n; i++) teams.add(String.valueOf(i));
        while (teams.size() > 1) {
            int m = teams.size();
            List<String> next = new ArrayList<>();
            for (int i = 0; i < m / 2; i++)
                next.add("(" + teams.get(i) + "," + teams.get(m - 1 - i) + ")");
            teams = next;
        }
        return teams.get(0);
    }
}
