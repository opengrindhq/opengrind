class Solution {
    public String primeIndexChars(String text) {
        int n = text.length();
        StringBuilder out = new StringBuilder();
        for (int i = 2; i < n; i++) {
            int d = 2;
            while (d * d <= i && i % d != 0) d++;
            // The loop passed the square root of i without finding a divisor.
            boolean prime = d * d > i;
            if (prime) out.append(text.charAt(i));
        }
        return out.toString();
    }
}
