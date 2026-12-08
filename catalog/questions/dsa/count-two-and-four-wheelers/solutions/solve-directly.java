class Solution {
    public int[] countVehicles(int vehicles, int wheels) {
        int four = (wheels - 2 * vehicles) / 2;
        return new int[]{vehicles - four, four};
    }
}
