class Solution {
    public int numOfUnplacedFruits(int[] fruits, int[] baskets) {
        boolean[] taken = new boolean[baskets.length];
        int unplaced = 0;
        for (int fruit : fruits) {
            boolean placed = false;
            for (int j = 0; j < baskets.length; j++) {
                if (!taken[j] && baskets[j] >= fruit) {
                    taken[j] = true;
                    placed = true;
                    break;
                }
            }
            if (!placed) unplaced++;
        }
        return unplaced;
    }
}
