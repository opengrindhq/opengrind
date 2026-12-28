class Solution {
    public int scoreOfStudents(String s, int[] answers) {
        int n = (s.length() + 1) / 2;
        int[] nums = new int[n];
        char[] ops = new char[n - 1];
        for (int p = 0; p < s.length(); p++) {
            if (p % 2 == 0) nums[p / 2] = s.charAt(p) - '0';
            else ops[p / 2] = s.charAt(p);
        }
        // reach[i][j]: every value the numbers i through j can make under some grouping.
        @SuppressWarnings("unchecked")
        Set<Long>[][] reach = new Set[n][n];
        for (int i = 0; i < n; i++)
            for (int j = i; j < n; j++) reach[i][j] = new HashSet<>();
        for (int i = 0; i < n; i++) reach[i][i].add((long) nums[i]);
        for (int length = 2; length <= n; length++)
            for (int i = 0; i + length - 1 < n; i++) {
                int j = i + length - 1;
                Set<Long> values = reach[i][j];
                for (int m = i; m < j; m++) {
                    // The operator after number m runs last, so each side is already one value.
                    char op = ops[m];
                    Set<Long> left = reach[i][m];
                    Set<Long> right = reach[m + 1][j];
                    for (long a : left)
                        for (long b : right)
                            values.add(op == '+' ? a + b : a * b);
                }
            }
        // The correct value: finish each product, then add it to the total.
        long total = 0, term = nums[0];
        for (int k = 0; k + 1 < n; k++) {
            int digit = nums[k + 1];
            if (ops[k] == '*') term *= digit;
            else {
                total += term;
                term = digit;
            }
        }
        long correct = total + term;
        Set<Long> anyOrder = reach[0][n - 1];
        int score = 0;
        for (int answer : answers) {
            int points = 0;
            if (answer == correct) points = 5;
            else if (anyOrder.contains((long) answer)) points = 2;
            score += points;
        }
        return score;
    }
}
