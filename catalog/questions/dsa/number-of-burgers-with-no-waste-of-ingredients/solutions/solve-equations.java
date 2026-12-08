class Solution {
    public int[] numOfBurgers(int tomatoSlices, int cheeseSlices) {
        int t = tomatoSlices, c = cheeseSlices;
        if (t % 2 != 0 || t < 2 * c || t > 4 * c) return new int[0];
        int jumbo = (t - 2 * c) / 2;
        return new int[]{jumbo, c - jumbo};
    }
}
