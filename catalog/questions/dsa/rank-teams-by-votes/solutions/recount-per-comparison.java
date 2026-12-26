class Solution {
    public String rankTeams(String[] votes) {
        String teams = votes[0];
        int size = teams.length();
        Character[] ranked = new Character[size];
        for (int i = 0; i < size; i++) {
            ranked[i] = teams.charAt(i);
        }
        Arrays.sort(ranked, (a, b) -> {
            int[] countsA = tally(votes, a), countsB = tally(votes, b);
            for (int place = 0; place < size; place++) {
                if (countsA[place] != countsB[place]) {
                    return Integer.compare(countsB[place], countsA[place]);
                }
            }
            return Character.compare(a, b);  // every place ties, so the alphabet decides
        });
        StringBuilder result = new StringBuilder();
        for (char team : ranked) {
            result.append(team);
        }
        return result.toString();
    }

    private int[] tally(String[] votes, char team) {
        int[] counts = new int[votes[0].length()];
        for (int place = 0; place < counts.length; place++) {
            for (String vote : votes) {
                if (vote.charAt(place) == team) counts[place]++;
            }
        }
        return counts;
    }
}
