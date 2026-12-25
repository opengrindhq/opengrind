class Solution {
    public int getWinner(int[] arr, int k) {
        List<Integer> line = new ArrayList<>();
        for (int value : arr) {
            line.add(value);
        }
        int streak = 0;
        // n wins in a row means the champion has beaten every other number, so it is the largest.
        while (streak < k && streak < arr.length) {
            int champion = line.get(0), challenger = line.get(1);
            int loser;
            if (champion > challenger) {
                streak++;
                loser = line.remove(1);
            } else {
                streak = 1;
                loser = line.remove(0);
            }
            line.add(loser);
        }
        return line.get(0);
    }
}
