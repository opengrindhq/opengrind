class Solution {
    public List<List<Integer>> combinationSum3(int k, int n) {
        List<List<Integer>> result = new ArrayList<>();
        // Every set of k digits in increasing order, starting with 1, 2, ..., k.
        List<Integer> digits = new ArrayList<>();
        for (int digit = 1; digit <= k; digit++) digits.add(digit);
        while (true) {
            int total = 0;
            for (int digit : digits) total += digit;
            if (total == n) result.add(new ArrayList<>(digits));
            // The next set: raise the last digit that can still go up, and restart the ones after it.
            int last = k - 1;
            while (last >= 0 && digits.get(last) == 10 - k + last) last--;
            if (last < 0) return result;
            digits.set(last, digits.get(last) + 1);
            for (int i = last + 1; i < k; i++) digits.set(i, digits.get(i - 1) + 1);
        }
    }
}
