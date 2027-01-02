class Solution {
    public int maxConsecutive(int bottom, int top, int[] special) {
        Set<Integer> specialSet = new HashSet<>();
        for (int floor : special) specialSet.add(floor);
        int best = 0, run = 0;
        for (int floor = bottom; floor <= top; floor++) {
            if (specialSet.contains(floor)) {
                run = 0;
            } else {
                run += 1;
                best = Math.max(best, run);
            }
        }
        return best;
    }
}
