class Solution {
    private String s;
    private long goal;
    private List<String> found;

    public List<String> addOperators(String num, int target) {
        s = num;
        goal = target;
        found = new ArrayList<>();
        extend(0, "", 0, 0);
        return found;
    }

    // value: the total so far; last: the last term, which a '*' replaces with its product.
    private void extend(int start, String expr, long value, long last) {
        if (start == s.length()) {
            if (value == goal) {
                found.add(expr);
            }
            return;
        }
        for (int end = start + 1; end <= s.length(); end++) {
            String digits = s.substring(start, end);
            if (digits.length() > 1 && digits.charAt(0) == '0') {
                break;
            }
            long operand = Long.parseLong(digits);
            if (start == 0) {
                extend(end, digits, operand, operand);
            } else {
                long plus = value + operand;
                long minus = value - operand;
                long rest = value - last; // the total without its last term
                long product = last * operand;
                long times = rest + product;
                extend(end, expr + "+" + digits, plus, operand);
                extend(end, expr + "-" + digits, minus, -operand);
                extend(end, expr + "*" + digits, times, product);
            }
        }
    }
}
