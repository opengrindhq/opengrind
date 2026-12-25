class Solution {
    public List<List<Integer>> findWinners(int[][] matches) {
        Map<Integer, Integer> losses = new TreeMap<>();  // keeps its keys in increasing order
        for (int[] match : matches) {
            int winner = match[0], loser = match[1];
            losses.putIfAbsent(winner, 0);
            int lost = losses.getOrDefault(loser, 0) + 1;
            losses.put(loser, lost);
        }
        List<Integer> zero = new ArrayList<>();
        List<Integer> one = new ArrayList<>();
        for (Map.Entry<Integer, Integer> entry : losses.entrySet()) {
            int player = entry.getKey();
            int total = entry.getValue();
            if (total == 0) {
                zero.add(player);
            } else if (total == 1) {
                one.add(player);
            }
        }
        List<List<Integer>> answer = new ArrayList<>();
        answer.add(zero);
        answer.add(one);
        return answer;
    }
}
