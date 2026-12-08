class Solution {
    public int[] diffWaysToCompute(String expression) {
        List<Integer> results = ways(expression, 0, expression.length(), new HashMap<>());
        int[] answer = new int[results.size()];
        for (int i = 0; i < answer.length; i++) {
            answer[i] = results.get(i);
        }
        return answer;
    }

    // The answer for each piece, keyed by where the piece starts and ends in the expression.
    private List<Integer> ways(String expression, int lo, int hi, Map<String, List<Integer>> memo) {
        String key = lo + "," + hi;
        if (memo.containsKey(key)) return memo.get(key);
        String piece = expression.substring(lo, hi);
        List<Integer> results = new ArrayList<>();
        if (piece.chars().allMatch(Character::isDigit)) {
            results.add(Integer.parseInt(piece));
        } else {
            for (int i = lo; i < hi; i++) {
                char ch = expression.charAt(i);
                if (ch != '+' && ch != '-' && ch != '*') continue;
                for (int a : ways(expression, lo, i, memo)) {
                    for (int b : ways(expression, i + 1, hi, memo)) {
                        if (ch == '+') results.add(a + b);
                        else if (ch == '-') results.add(a - b);
                        else results.add(a * b);
                    }
                }
            }
        }
        memo.put(key, results);
        return results;
    }
}
