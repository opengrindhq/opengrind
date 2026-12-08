class Solution {
    public int numSteps(String s) {
        int steps = 0;
        int carry = 0;
        for (int i = s.length() - 1; i > 0; i--) {
            int total = (s.charAt(i) - '0') + carry;
            if (total == 0) {
                steps += 1;
            } else if (total == 1) {
                steps += 2;
                carry = 1;
            } else {
                steps += 1;
                carry = 1;
            }
        }
        return steps + carry;
    }
}
