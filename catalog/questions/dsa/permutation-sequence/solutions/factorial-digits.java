class Solution {
    public String getPermutation(int n, int k) {
        int[] fact = new int[n + 1];
        fact[0] = 1;
        for (int i = 1; i <= n; i++) {
            fact[i] = fact[i - 1] * i;
        }
        List<Integer> digits = new ArrayList<>();
        for (int i = 1; i <= n; i++) {
            digits.add(i);
        }
        StringBuilder out = new StringBuilder();
        k--;
        for (int size = n; size >= 1; size--) {
            int index = k / fact[size - 1];
            k %= fact[size - 1];
            out.append(digits.remove(index));
        }
        return out.toString();
    }
}
