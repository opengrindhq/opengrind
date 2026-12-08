class Solution {
    public String rankTeams(String[] votes) {
        String teams = votes[0];
        int size = teams.length();
        int[][] counts = new int[26][size];
        for (String vote : votes) {
            for (int position = 0; position < vote.length(); position++) {
                counts[vote.charAt(position) - 'A'][position]++;
            }
        }
        Character[] order = new Character[size];
        for (int i = 0; i < size; i++) {
            order[i] = teams.charAt(i);
        }
        Arrays.sort(order, (a, b) -> {
            int[] ca = counts[a - 'A'];
            int[] cb = counts[b - 'A'];
            for (int p = 0; p < size; p++) {
                if (ca[p] != cb[p]) {
                    return Integer.compare(cb[p], ca[p]);
                }
            }
            return Character.compare(a, b);
        });
        StringBuilder result = new StringBuilder();
        for (char team : order) {
            result.append(team);
        }
        return result.toString();
    }
}
