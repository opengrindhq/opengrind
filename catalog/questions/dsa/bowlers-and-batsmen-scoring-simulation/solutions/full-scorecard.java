class Solution {
    public List<List<Integer>> battingStats(int[] bowlers, int[] batsmen) {
        List<List<String>> card = new ArrayList<>();
        for (int bat : batsmen) {
            List<String> row = new ArrayList<>();
            card.add(row);
            int batDouble = 2 * bat;
            for (int bowl : bowlers) {
                int bowlDouble = 2 * bowl;
                String ball;
                if (bat >= bowlDouble) ball = "six";
                else if (bowl >= batDouble) ball = "out";
                else if (bat > bowl) ball = "one";
                else ball = "dot";
                row.add(ball);
            }
        }
        List<List<Integer>> result = new ArrayList<>();
        for (List<String> row : card) {
            int sixes = Collections.frequency(row, "six");
            int ones = Collections.frequency(row, "one");
            int dots = Collections.frequency(row, "dot");
            int outs = Collections.frequency(row, "out");
            int runs = 6 * sixes + ones;
            int average = outs > 0 ? runs / outs : 0;
            result.add(Arrays.asList(runs, dots, outs, average));
        }
        return result;
    }
}
