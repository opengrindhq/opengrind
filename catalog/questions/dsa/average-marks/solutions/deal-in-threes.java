class Solution {
    public List<String> averageMarks(char[] initials, int[][] marks) {
        List<String> out = new ArrayList<>();
        for (int i = 0; i < initials.length; i++) {
            int total = marks[i][0] + marks[i][1] + marks[i][2];
            int left = total;
            int whole = 0;
            while (left >= 3) {
                left -= 3;  // One point for each of the three shares.
                whole++;
            }
            out.add(initials[i] + " " + whole);
        }
        return out;
    }
}
