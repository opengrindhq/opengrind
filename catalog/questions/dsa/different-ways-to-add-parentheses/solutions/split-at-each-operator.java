class Solution {
    public int[] diffWaysToCompute(String expression) {
        List<Integer> results = ways(expression);
        int[] answer = new int[results.size()];
        for (int i = 0; i < answer.length; i++) {
            answer[i] = results.get(i);
        }
        return answer;
    }

    private List<Integer> ways(String expression) {
        List<Integer> results = new ArrayList<>();
        if (expression.chars().allMatch(Character::isDigit)) {
            results.add(Integer.parseInt(expression));
            return results;
        }
        for (int i = 0; i < expression.length(); i++) {
            char ch = expression.charAt(i);
            if (ch != '+' && ch != '-' && ch != '*') continue;
            // The operator at i is the last one performed, so both sides are worked out on their own.
            List<Integer> lefts = ways(expression.substring(0, i));
            List<Integer> rights = ways(expression.substring(i + 1));
            for (int a : lefts) {
                for (int b : rights) {
                    int value = ch == '+' ? a + b : ch == '-' ? a - b : a * b;
                    results.add(value);
                }
            }
        }
        return results;
    }
}
