class Solution {
    public long minimumSteps(String s) {
        char[] balls = s.toCharArray();
        long steps = 0;
        boolean swapped = true;
        while (swapped) {
            swapped = false;
            for (int i = 0; i < balls.length - 1; i++) {
                if (balls[i] == '1' && balls[i + 1] == '0') {
                    balls[i] = '0';
                    balls[i + 1] = '1';
                    steps++;
                    swapped = true;
                }
            }
        }
        return steps;
    }
}
