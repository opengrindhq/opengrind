class Solution {
    public int minMovesToSeat(int[] seats, int[] students) {
        int[] seatLine = seats.clone();
        int[] studentLine = students.clone();
        Arrays.sort(seatLine);
        Arrays.sort(studentLine);
        int total = 0;
        for (int i = 0; i < seatLine.length; i++) {
            int student = studentLine[i], seat = seatLine[i];
            int walk = Math.abs(student - seat);
            total += walk;
        }
        return total;
    }
}
