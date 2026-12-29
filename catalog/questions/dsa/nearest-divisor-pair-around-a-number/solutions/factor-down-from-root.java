class Solution {
    public int[] closestDivisors(int num) {
        int[] best = null;
        int bestGap = 0;
        for (int target : new int[] {num + 1, num + 2}) {
            int a = (int) Math.sqrt(target);
            int remainder = target % a;
            while (remainder > 0) {
                a--;
                remainder = target % a;
            }
            int b = target / a;
            int gap = b - a;
            if (best == null || gap < bestGap) {
                best = new int[] {a, b};
                bestGap = gap;
            }
        }
        return best;
    }
}
