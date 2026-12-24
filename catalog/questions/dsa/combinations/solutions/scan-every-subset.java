class Solution {
    public List<List<Integer>> combine(int n, int k) {
        List<List<Integer>> result = new ArrayList<>();
        for (int mask = 0; mask < (1 << n); mask++) {
            // bits[i] is '1' when this subset holds the number i + 1.
            char[] bits = new char[n];
            int size = 0;
            for (int i = 0; i < n; i++) {
                bits[i] = (mask >> i & 1) == 1 ? '1' : '0';
                if (bits[i] == '1') size++;
            }
            if (size == k) {
                List<Integer> chosen = new ArrayList<>();
                for (int i = 0; i < n; i++) {
                    if (bits[i] == '1') chosen.add(i + 1);
                }
                result.add(chosen);
            }
        }
        return result;
    }
}
