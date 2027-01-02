class Solution {
    public int[] gcdQueries(int[] a, String[] b) {
        int[] answers = new int[a.length];
        for (int i = 0; i < a.length; i++) {
            int x = a[i];
            int answer = 1;
            // The first number that divides both is the largest, since d counts down.
            for (int d = x; d > 0; d--) {
                int over = x % d;
                if (over != 0) continue;
                long left = remainder(b[i], d);
                if (left == 0) {
                    answer = d;
                    break;
                }
            }
            answers[i] = answer;
        }
        return answers;
    }

    private long remainder(String digits, int d) {
        long r = 0;
        for (int k = 0; k < digits.length(); k++) {
            long value = r * 10 + (digits.charAt(k) - '0');
            r = value % d;
        }
        return r;
    }
}
