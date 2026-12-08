class Solution {
    public int scoreOfStudents(String s, int[] answers) {
        int n = (s.length() + 1) / 2;
        int[] nums = new int[n];
        char[] ops = new char[n - 1];
        for (int i = 0; i < s.length(); i++) {
            if (i % 2 == 0) nums[i / 2] = s.charAt(i) - '0';
            else ops[i / 2] = s.charAt(i);
        }
        @SuppressWarnings("unchecked")
        Set<Long>[][] reach = new Set[n][n];
        for (int i = 0; i < n; i++)
            for (int j = i; j < n; j++) reach[i][j] = new HashSet<>();
        for (int i = 0; i < n; i++) reach[i][i].add((long) nums[i]);
        for (int len = 2; len <= n; len++)
            for (int i = 0; i + len - 1 < n; i++) {
                int j = i + len - 1;
                for (int m = i; m < j; m++)
                    for (long a : reach[i][m])
                        for (long b : reach[m + 1][j])
                            reach[i][j].add(ops[m] == '+' ? a + b : a * b);
            }
        long total = 0, term = nums[0];
        for (int m = 0; m + 1 < n; m++) {
            if (ops[m] == '*') term *= nums[m + 1];
            else {
                total += term;
                term = nums[m + 1];
            }
        }
        long correct = total + term;
        Set<Long> anyOrder = reach[0][n - 1];
        int score = 0;
        for (int a : answers) {
            if (a == correct) score += 5;
            else if (anyOrder.contains((long) a)) score += 2;
        }
        return score;
    }
}
