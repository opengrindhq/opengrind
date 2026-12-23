class Solution {
    public String fractionToDecimal(int numerator, int denominator) {
        if (numerator == 0) return "0";
        String sign = ((numerator < 0) != (denominator < 0)) ? "-" : "";
        long num = Math.abs((long) numerator);
        long den = Math.abs((long) denominator);
        long whole = num / den;
        long leftover = num % den;
        if (leftover == 0) return sign + whole;
        StringBuilder digits = new StringBuilder();
        Map<Long, Integer> position = new HashMap<>();
        while (leftover != 0 && !position.containsKey(leftover)) {
            position.put(leftover, digits.length());
            long amount = leftover * 10;
            long digit = amount / den;
            digits.append(digit);
            leftover = amount % den;
        }
        String decimal = digits.toString();
        if (leftover != 0) {
            int start = position.get(leftover);
            decimal = decimal.substring(0, start) + "(" + decimal.substring(start) + ")";
        }
        return sign + whole + "." + decimal;
    }
}
