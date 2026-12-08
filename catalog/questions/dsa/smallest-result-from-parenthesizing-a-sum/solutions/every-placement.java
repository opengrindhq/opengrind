class Solution {
    public String smallestParenthesizedSum(String expression) {
        int plus = expression.indexOf('+');
        String left = expression.substring(0, plus);
        String right = expression.substring(plus + 1);
        long bestValue = -1;
        String bestText = "";
        for (int i = 0; i < left.length(); i++) {
            for (int j = 1; j <= right.length(); j++) {
                long outerLeft = i > 0 ? Long.parseLong(left.substring(0, i)) : 1;
                long outerRight = j < right.length() ? Long.parseLong(right.substring(j)) : 1;
                long value = outerLeft * (Long.parseLong(left.substring(i)) + Long.parseLong(right.substring(0, j))) * outerRight;
                if (bestValue < 0 || value < bestValue) {
                    bestValue = value;
                    bestText = left.substring(0, i) + "(" + left.substring(i) + "+" + right.substring(0, j) + ")" + right.substring(j);
                }
            }
        }
        return bestText;
    }
}
