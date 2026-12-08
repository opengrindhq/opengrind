class Solution {
    public List<List<Integer>> findWinners(int[][] matches) {
        Map<Integer, Integer> losses = new TreeMap<>();
        for (int[] match : matches) {
            losses.putIfAbsent(match[0], 0);
            losses.merge(match[1], 1, Integer::sum);
        }
        List<Integer> zero = new ArrayList<>();
        List<Integer> one = new ArrayList<>();
        for (Map.Entry<Integer, Integer> entry : losses.entrySet()) {
            if (entry.getValue() == 0) {
                zero.add(entry.getKey());
            } else if (entry.getValue() == 1) {
                one.add(entry.getKey());
            }
        }
        List<List<Integer>> answer = new ArrayList<>();
        answer.add(zero);
        answer.add(one);
        return answer;
    }
}
