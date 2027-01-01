class Solution {
    public boolean isBalanced(String num) {
        List<Integer> evenDigits = new ArrayList<>();
        List<Integer> oddDigits = new ArrayList<>();
        for (int position = 0; position < num.length(); position++) {
            int digit = num.charAt(position) - '0';
            if (position % 2 == 0) {
                evenDigits.add(digit);
            } else {
                oddDigits.add(digit);
            }
        }
        int evenTotal = 0;
        for (int digit : evenDigits) {
            evenTotal += digit;
        }
        int oddTotal = 0;
        for (int digit : oddDigits) {
            oddTotal += digit;
        }
        return evenTotal == oddTotal;
    }
}
