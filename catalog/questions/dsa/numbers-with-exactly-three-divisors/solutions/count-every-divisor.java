class Solution {
    public int[] numbersWithThreeDivisors(int n) {
        List<Integer> result = new ArrayList<>();
        for (int k = 1; k <= n; k++) {
            List<Integer> divisors = new ArrayList<>();
            for (int d = 1; d <= k; d++) {
                if (k % d == 0) divisors.add(d);
            }
            int count = divisors.size();
            if (count == 3) result.add(k);
        }
        int[] out = new int[result.size()];
        for (int i = 0; i < out.length; i++) out[i] = result.get(i);
        return out;
    }
}
