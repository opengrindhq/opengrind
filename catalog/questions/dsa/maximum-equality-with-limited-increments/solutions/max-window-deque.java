class Solution {
    public int maxEqualLength(int[] a, int x) {
        ArrayDeque<Integer> maxes = new ArrayDeque<>();  // positions whose values fall from front to back
        long total = 0;
        int left = 0, best = 0;
        for (int right = 0; right < a.length; right++) {
            int value = a[right];
            total += value;
            // No larger than value, and it leaves sooner.
            while (!maxes.isEmpty() && a[maxes.peekLast()] <= value) maxes.pollLast();
            maxes.offerLast(right);
            int size = right - left + 1;
            long high = a[maxes.peekFirst()];
            // Raising every element in the window to its largest costs this much.
            long cost = size * high - total;
            while (cost > x) {
                total -= a[left];
                if (maxes.peekFirst() == left) maxes.pollFirst();
                left++;
                size--;
                high = a[maxes.peekFirst()];
                cost = size * high - total;
            }
            best = Math.max(best, size);
        }
        return best;
    }
}
