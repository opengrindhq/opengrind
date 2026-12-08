class Solution {
    public String solveEquation(String equation) {
        int split = equation.indexOf('=');
        long[] left = readSide(equation.substring(0, split));
        long[] right = readSide(equation.substring(split + 1));
        long xCoef = left[0] - right[0];
        long plain = right[1] - left[1];
        if (xCoef == 0) {
            return plain == 0 ? "Infinite solutions" : "No solution";
        }
        return "x=" + (plain / xCoef);
    }

    // Returns the x total and the plain total of one side, in that order.
    private long[] readSide(String side) {
        long xTotal = 0;
        long plainTotal = 0;
        int i = 0;
        while (i < side.length()) {
            long sign = 1;
            if (side.charAt(i) == '+' || side.charAt(i) == '-') {
                if (side.charAt(i) == '-') sign = -1;
                i++;
            }
            int start = i;
            while (i < side.length() && Character.isDigit(side.charAt(i))) i++;
            long value = i > start ? Long.parseLong(side.substring(start, i)) : 1;
            if (i < side.length() && side.charAt(i) == 'x') {
                xTotal += sign * value;
                i++;
            } else {
                plainTotal += sign * value;
            }
        }
        return new long[] {xTotal, plainTotal};
    }
}
