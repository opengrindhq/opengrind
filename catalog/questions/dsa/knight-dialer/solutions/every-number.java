class Solution {
    public int knightDialer(int n) {
        final long MOD = 1_000_000_007L;
        // The digits one jump away from each digit. Every jump also works backwards, so these are the digits it comes from.
        int[][] moves = {{4, 6}, {6, 8}, {7, 9}, {4, 8}, {0, 3, 9}, {}, {0, 1, 7}, {2, 6}, {1, 3}, {2, 4}};
        List<List<String>> ends_on = new ArrayList<>();  // every number so far, kept by its last digit
        for (int digit = 0; digit < 10; digit++) ends_on.add(List.of(String.valueOf(digit)));
        for (int jump = 1; jump < n; jump++) {
            List<List<String>> longer = new ArrayList<>();
            for (int digit = 0; digit < 10; digit++) {
                longer.add(new ArrayList<>());
                for (int source : moves[digit]) {
                    for (String number : ends_on.get(source)) {
                        longer.get(digit).add(number + digit);
                    }
                }
            }
            ends_on = longer;
        }
        long total = 0;
        for (List<String> numbers : ends_on) total += numbers.size();
        return (int) (total % MOD);
    }
}
