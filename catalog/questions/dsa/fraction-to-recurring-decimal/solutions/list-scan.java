class Solution {
    public String fractionToDecimal(int numerator, int denominator) {
        if (numerator == 0) return "0";
        String sign = ((numerator < 0) != (denominator < 0)) ? "-" : "";
        long num = Math.abs((long) numerator);
        long den = Math.abs((long) denominator);
        long whole = num / den;
        long first = num % den;
        if (first == 0) return sign + whole;
        StringBuilder digits = new StringBuilder();
        List<Long> seen = new ArrayList<>();
        long leftover = first;
        while (leftover != 0 && !seen.contains(leftover)) {
            seen.add(leftover);
            long amount = leftover * 10;
            long digit = amount / den;
            digits.append(digit);
            leftover = amount % den;
        }
        String decimal = digits.toString();
        if (leftover != 0) {
            int start = seen.indexOf(leftover);
            decimal = decimal.substring(0, start) + "(" + decimal.substring(start) + ")";
        }
        return sign + whole + "." + decimal;
    }
}
