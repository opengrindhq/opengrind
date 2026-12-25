class Solution {
    private boolean isPrime(int n) {
        if (n < 2) return false;
        for (int d = 2; d < n; d++) {
            if (n % d == 0) return false;
        }
        return true;
    }

    private boolean allPrimeDigits(int n) {
        String digits = Integer.toString(n);
        for (char c : digits.toCharArray()) {
            if (c != '2' && c != '3' && c != '5' && c != '7') return false;
        }
        return true;
    }

    public int[] countMegaprimes(int[][] queries) {
        int[] answer = new int[queries.length];
        for (int i = 0; i < queries.length; i++) {
            int left = queries[i][0], right = queries[i][1];
            int count = 0;
            for (int n = left; n <= right; n++) {
                if (isPrime(n) && allPrimeDigits(n)) count++;
            }
            answer[i] = count;
        }
        return answer;
    }
}
