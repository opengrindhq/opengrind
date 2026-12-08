class Solution {
    public int minimumPairMerges(int[] nums) {
        List<Integer> a = new ArrayList<>();
        for (int x : nums) {
            a.add(x);
        }
        int steps = 0;
        while (true) {
            boolean sorted = true;
            int best = -1;  // leftmost pair with the smallest sum
            for (int i = 0; i + 1 < a.size(); i++) {
                if (a.get(i) > a.get(i + 1)) {
                    sorted = false;
                }
                if (best == -1 || a.get(i) + a.get(i + 1) < a.get(best) + a.get(best + 1)) {
                    best = i;
                }
            }
            if (sorted) {
                return steps;
            }
            a.set(best, a.get(best) + a.get(best + 1));
            a.remove(best + 1);
            steps++;
        }
    }
}
