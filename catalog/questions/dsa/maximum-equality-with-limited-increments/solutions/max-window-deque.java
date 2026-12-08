class Solution {
    public int maxEqualLength(int[] a, int x) {
        ArrayDeque<Integer> maxes = new ArrayDeque<>();
        long total = 0;
        int best = 0, left = 0;
        for (int right = 0; right < a.length; right++) {
            total += a[right];
            while (!maxes.isEmpty() && a[maxes.peekLast()] <= a[right]) maxes.pollLast();
            maxes.offerLast(right);
            while ((long) (right - left + 1) * a[maxes.peekFirst()] - total > x) {
                total -= a[left];
                if (maxes.peekFirst() == left) maxes.pollFirst();
                left++;
            }
            best = Math.max(best, right - left + 1);
        }
        return best;
    }
}
