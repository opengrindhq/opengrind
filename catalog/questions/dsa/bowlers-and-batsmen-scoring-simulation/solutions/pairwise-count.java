class Solution {
    public List<List<Integer>> battingStats(int[] bowlers, int[] batsmen) {
        List<List<Integer>> result = new ArrayList<>();
        for (int bat : batsmen) {
            int runs = 0, dots = 0, outs = 0;
            for (int bowl : bowlers) {
                if (bat >= 2 * bowl) runs += 6;
                else if (bowl >= 2 * bat) outs++;
                else if (bat > bowl) runs++;
                else dots++;
            }
            int avg = outs > 0 ? runs / outs : 0;
            result.add(Arrays.asList(runs, dots, outs, avg));
        }
        return result;
    }
}
