class Solution {
    public int kthFactor(int n, int k) {
        List<Integer> small = new ArrayList<>();
        List<Integer> partners = new ArrayList<>();
        for (int d = 1; d * d <= n; d++) {
            int other = n / d;
            int remainder = n % d;
            if (remainder == 0) {
                small.add(d);
                if (other != d) {
                    partners.add(other);
                }
            }
        }
        List<Integer> factors = new ArrayList<>(small);
        for (int i = partners.size() - 1; i >= 0; i--) {
            factors.add(partners.get(i));
        }
        return k <= factors.size() ? factors.get(k - 1) : -1;
    }
}
