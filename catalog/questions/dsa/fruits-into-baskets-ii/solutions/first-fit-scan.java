class Solution {
    public int numOfUnplacedFruits(int[] fruits, int[] baskets) {
        boolean[] taken = new boolean[baskets.length];
        int unplaced = 0;
        for (int i = 0; i < fruits.length; i++) {
            int fruit = fruits[i];
            boolean placed = false;
            for (int j = 0; j < baskets.length; j++) {
                int capacity = baskets[j];
                boolean free = !taken[j];
                boolean fits = capacity >= fruit;
                if (free && fits) {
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
