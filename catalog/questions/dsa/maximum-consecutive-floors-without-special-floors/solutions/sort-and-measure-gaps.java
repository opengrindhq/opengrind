class Solution {
    public int maxConsecutive(int bottom, int top, int[] special) {
        int[] floors = Arrays.copyOf(special, special.length + 1);
        Arrays.sort(floors, 0, special.length);
        floors[special.length] = top + 1;
        int best = 0, prev = bottom - 1;
        for (int cur : floors) {
            int plain = cur - prev - 1;
            best = Math.max(best, plain);
            prev = cur;
        }
        return best;
    }
}
