/** Reads a whole number written in digits, with an optional minus, 1 to 15 digits long. */
class WholeNumber {
    static Long parse(String text, boolean allowMinus) {
        boolean minus = text.startsWith("-");
        if (minus && !allowMinus) {
            return null;
        }
        String digits = minus ? text.substring(1) : text;
        if (digits.isEmpty() || digits.length() > 15) {
            return null;
        }
        long value = 0;
        for (int i = 0; i < digits.length(); i++) {
            char c = digits.charAt(i);
            if (c < '0' || c > '9') {
                return null;
            }
            value = value * 10 + (c - '0');
        }
        return minus ? -value : value;
    }
}
