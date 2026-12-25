class Solution {
    public List<List<Integer>> findWinners(int[][] matches) {
        Set<Integer> players = new TreeSet<>();
        for (int[] match : matches) {
            players.add(match[0]);
            players.add(match[1]);
        }
        List<Integer> zero = new ArrayList<>();
        List<Integer> one = new ArrayList<>();
        for (int player : players) {
            int lost = 0;
            for (int[] match : matches) {
                if (match[1] == player) {
                    lost++;
                }
            }
            if (lost == 0) {
                zero.add(player);
            } else if (lost == 1) {
                one.add(player);
            }
        }
        List<List<Integer>> answer = new ArrayList<>();
        answer.add(zero);
        answer.add(one);
        return answer;
    }
}
