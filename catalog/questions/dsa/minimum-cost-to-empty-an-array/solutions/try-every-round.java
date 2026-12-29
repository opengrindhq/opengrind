class Solution {
    public int minCost(int[] nums) {
        return cheapest(nums);
    }

    // The least total that empties `rest`, found by trying every element a round can leave.
    private int cheapest(int[] rest) {
        if (rest.length < 3) {
            return rest.length == 1 ? rest[0] : Math.max(rest[0], rest[1]);
        }
        int best = -1;
        for (int i = 0; i < 3; i++) {
            int kept = rest[i];
            int one = rest[i == 0 ? 1 : 0];
            int two = rest[i == 2 ? 1 : 2];
            int pay = Math.max(one, two);
            int[] left = new int[rest.length - 2];
            left[0] = kept;
            System.arraycopy(rest, 3, left, 1, rest.length - 3);
            int after = cheapest(left);
            int total = pay + after;
            if (best == -1 || total < best) {
                best = total;
            }
        }
        return best;
    }
}
