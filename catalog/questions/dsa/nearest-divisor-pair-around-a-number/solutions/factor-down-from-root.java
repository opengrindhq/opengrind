class Solution {
    public int[] closestDivisors(int num) {
        int[] best = null;
        for (int target : new int[] {num + 1, num + 2}) {
            int a = (int) Math.sqrt(target);
            while (target % a != 0) a--;
            int[] pair = {a, target / a};
            if (best == null || pair[1] - pair[0] < best[1] - best[0]) best = pair;
        }
        return best;
    }
}
