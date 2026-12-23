class Solution {
    public int evalRPN(String[] tokens) {
        List<String> rest = new ArrayList<>(Arrays.asList(tokens));
        while (rest.size() > 1) {
            int at = 0; // the first operator in what is left
            while (!"+-*/".contains(rest.get(at))) at++;
            String operator = rest.get(at);
            int left = Integer.parseInt(rest.get(at - 2));
            int right = Integer.parseInt(rest.get(at - 1));
            int result;
            switch (operator) {
                case "+": result = left + right; break;
                case "-": result = left - right; break;
                case "*": result = left * right; break;
                default: result = left / right; // Java division truncates toward zero
            }
            rest.set(at - 2, String.valueOf(result)); // one value takes the place of three tokens
            rest.subList(at - 1, at + 1).clear();
        }
        return Integer.parseInt(rest.get(0));
    }
}
