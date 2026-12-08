class Solution {
    public int stonePileResult(int[] aliceValues, int[] bobValues) {
        int n = aliceValues.length;
        Integer[] order = new Integer[n];
        for (int i = 0; i < n; i++) {
            order[i] = i;
        }
        Arrays.sort(order, (x, y) -> Integer.compare(
            bobValues[y] + aliceValues[y], bobValues[x] + aliceValues[x]));
        long difference = 0;
        for (int turn = 0; turn < n; turn++) {
            int i = order[turn];
            if (turn % 2 == 0) {
                difference += aliceValues[i];
            } else {
                difference -= bobValues[i];
            }
        }
        return Long.signum(difference);
    }
}
