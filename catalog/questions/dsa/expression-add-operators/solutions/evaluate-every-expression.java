class Solution {
    public List<String> addOperators(String num, int target) {
        String[] signs = {"", "+", "-", "*"};
        List<String> found = new ArrayList<>();
        int gaps = num.length() - 1;
        long total = 1L << (2 * gaps);
        // Written in base 4, choice has one digit for each gap: nothing, +, - or *.
        for (long choice = 0; choice < total; choice++) {
            StringBuilder built = new StringBuilder();
            built.append(num.charAt(0));
            for (int gap = 0; gap < gaps; gap++) {
                built.append(signs[(int) (choice >> (2 * (gaps - 1 - gap))) & 3]);
                built.append(num.charAt(gap + 1));
            }
            String expr = built.toString();
            if (hasLeadingZero(expr)) {
                continue;
            }
            long value = evaluate(expr);
            if (value == target) {
                found.add(expr);
            }
        }
        return found;
    }

    private static boolean hasLeadingZero(String expr) {
        for (int i = 0; i + 1 < expr.length(); i++) {
            boolean startsNumber = i == 0 || !Character.isDigit(expr.charAt(i - 1));
            if (startsNumber && expr.charAt(i) == '0' && Character.isDigit(expr.charAt(i + 1))) {
                return true;
            }
        }
        return false;
    }

    // Reads the expression term by term: a '*' stays inside the term, a '+' or '-' ends it.
    private static long evaluate(String expr) {
        long sum = 0;
        long term = 1;
        long number = 0;
        int sign = 1;
        for (char c : expr.toCharArray()) {
            if (Character.isDigit(c)) {
                number = number * 10 + (c - '0');
                continue;
            }
            term *= number;
            number = 0;
            if (c != '*') {
                sum += sign * term;
                term = 1;
                sign = c == '+' ? 1 : -1;
            }
        }
        return sum + sign * term * number;
    }
}
