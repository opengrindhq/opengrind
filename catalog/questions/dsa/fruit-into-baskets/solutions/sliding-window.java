class Solution {
    public int totalFruit(int[] fruits) {
        Map<Integer, Integer> counts = new HashMap<>();
        int left = 0;
        int best = 0;
        for (int right = 0; right < fruits.length; right++) {
            counts.merge(fruits[right], 1, Integer::sum);
            while (counts.size() > 2) {
                int gone = fruits[left];
                int remaining = counts.get(gone) - 1;
                if (remaining == 0) {
                    counts.remove(gone);
                } else {
                    counts.put(gone, remaining);
                }
                left++;
            }
            best = Math.max(best, right - left + 1);
        }
        return best;
    }
}
