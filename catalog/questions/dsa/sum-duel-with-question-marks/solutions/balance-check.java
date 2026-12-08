class Solution {
    public boolean sumGame(String num) {
        int half = num.length() / 2;
        long leftSum = 0, rightSum = 0;
        int leftMarks = 0, rightMarks = 0;
        for (int i = 0; i < num.length(); i++) {
            char c = num.charAt(i);
            if (i < half) {
                if (c == '?') {
                    leftMarks++;
                } else {
                    leftSum += c - '0';
                }
            } else {
                if (c == '?') {
                    rightMarks++;
                } else {
                    rightSum += c - '0';
                }
            }
        }
        if ((leftMarks + rightMarks) % 2 == 1) {
            return true;
        }
        return 2 * (leftSum - rightSum) != 9L * (rightMarks - leftMarks);
    }
}
