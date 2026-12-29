class Solution {
    public long minimumCost(int[] nums) {
        long best = -1;
        long start = 1; // the smallest front half of this length
        for (int length = 1; length < 10; length++) {
            if (length > 1 && length % 2 == 1) start *= 10;
            // The front half fixes the whole palindrome, so walk the front halves.
            for (long half = start; half < start * 10; half++) {
                String front = Long.toString(half);
                String back = length % 2 == 1 ? front.substring(0, front.length() - 1) : front;
                long y = Long.parseLong(front + new StringBuilder(back).reverse());
                long cost = 0;
                for (int x : nums) cost += Math.abs(x - y);
                if (best < 0 || cost < best) best = cost;
            }
        }
        return best;
    }
}
