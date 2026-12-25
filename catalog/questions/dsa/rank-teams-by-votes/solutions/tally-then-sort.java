class Solution {
    public String rankTeams(String[] votes) {
        String teams = votes[0];
        int size = teams.length();
        int[][] counts = new int[26][];
        for (char team : teams.toCharArray()) {
            counts[team - 'A'] = new int[size];
        }
        for (String vote : votes) {
            for (int place = 0; place < size; place++) {
                counts[vote.charAt(place) - 'A'][place]++;
            }
        }
        Character[] ranked = new Character[size];
        for (int i = 0; i < size; i++) {
            ranked[i] = teams.charAt(i);
        }
        Arrays.sort(ranked, (a, b) -> {
            int[] countsA = counts[a - 'A'];
            int[] countsB = counts[b - 'A'];
            for (int place = 0; place < size; place++) {
                if (countsA[place] != countsB[place]) {
                    return Integer.compare(countsB[place], countsA[place]);
                }
            }
            return Character.compare(a, b);  // the letter breaks a full tie
        });
        StringBuilder result = new StringBuilder();
        for (char team : ranked) {
            result.append(team);
        }
        return result.toString();
    }
}
