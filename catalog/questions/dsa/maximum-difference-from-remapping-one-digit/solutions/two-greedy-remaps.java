class Solution {
    public int minMaxDifference(int num) {
        String digits = Integer.toString(num);
        char leading = digits.charAt(0);
        char growing = 0;  // the first digit below nine, once the loop meets it
        StringBuilder largest = new StringBuilder(), smallest = new StringBuilder();
        for (char digit : digits.toCharArray()) {
            if (growing == 0 && digit != '9') growing = digit;
            largest.append(digit == growing ? '9' : digit);
            smallest.append(digit == leading ? '0' : digit);
        }
        return Integer.parseInt(largest.toString()) - Integer.parseInt(smallest.toString());
    }
}
