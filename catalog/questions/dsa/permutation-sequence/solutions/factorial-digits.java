class Solution {
    public String getPermutation(int n, int k) {
        int[] fact = new int[n + 1];
        fact[0] = 1;
        List<Integer> digits = new ArrayList<>(); // digits not used yet, in order
        for (int i = 1; i <= n; i++) {
            fact[i] = fact[i - 1] * i;
            digits.add(i);
        }
        int skip = k - 1; // arrangements that come before the answer
        StringBuilder out = new StringBuilder();
        for (int size = n; size >= 1; size--) {
            int block = fact[size - 1]; // arrangements behind each choice of digit
            int index = skip / block; // whole blocks to pass
            skip %= block;
            int digit = digits.remove(index);
            out.append(digit);
        }
        return out.toString();
    }
}
