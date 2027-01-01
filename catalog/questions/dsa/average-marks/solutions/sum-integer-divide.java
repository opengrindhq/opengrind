class Solution {
    public List<String> averageMarks(char[] initials, int[][] marks) {
        List<String> out = new ArrayList<>();
        for (int i = 0; i < initials.length; i++) {
            int total = marks[i][0] + marks[i][1] + marks[i][2];
            int whole = total / 3;  // Drops the fraction.
            out.add(initials[i] + " " + whole);
        }
        return out;
    }
}
