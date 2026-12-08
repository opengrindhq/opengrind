class Solution {
    public int minMovesToSeat(int[] seats, int[] students) {
        int[] s = seats.clone();
        int[] t = students.clone();
        Arrays.sort(s);
        Arrays.sort(t);
        int moves = 0;
        for (int i = 0; i < s.length; i++) {
            moves += Math.abs(s[i] - t[i]);
        }
        return moves;
    }
}
