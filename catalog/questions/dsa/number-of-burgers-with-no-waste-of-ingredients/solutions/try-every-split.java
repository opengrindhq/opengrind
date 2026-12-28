class Solution {
    public int[] numOfBurgers(int tomatoSlices, int cheeseSlices) {
        // One cheese slice goes in each burger, so every try makes cheeseSlices burgers.
        for (int jumbo = 0; jumbo <= cheeseSlices; jumbo++) {
            int small = cheeseSlices - jumbo;
            int used = 4 * jumbo + 2 * small;
            if (used == tomatoSlices) return new int[]{jumbo, small};
        }
        return new int[0];
    }
}
