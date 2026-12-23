class Solution {
    public int totalFruit(int[] fruits) {
        int n = fruits.length;
        int best = 0;
        for (int start = 0; start < n; start++) {
            Set<Integer> kinds = new HashSet<>();
            for (int right = start; right < n; right++) {
                kinds.add(fruits[right]);
                if (kinds.size() > 2) {
                    break;
                }
                int length = right - start + 1;
                best = Math.max(best, length);
            }
        }
        return best;
    }
}
