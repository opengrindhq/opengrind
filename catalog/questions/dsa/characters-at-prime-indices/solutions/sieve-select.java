class Solution {
    public String primeIndexChars(String text) {
        int n = text.length();
        boolean[] isPrime = new boolean[n];
        for (int i = 2; i < n; i++) isPrime[i] = true;
        for (int i = 2; i < n; i++) {
            if (isPrime[i]) {
                // A multiple between i and i * i has a smaller prime factor, so it is already struck out.
                int square = i * i;
                for (int j = square; j < n; j += i) isPrime[j] = false;
            }
        }
        StringBuilder out = new StringBuilder();
        for (int i = 0; i < n; i++) {
            if (isPrime[i]) out.append(text.charAt(i));
        }
        return out.toString();
    }
}
