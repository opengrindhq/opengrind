class Solution {
    public int[] countVehicles(int vehicles, int wheels) {
        int extra = wheels - 2 * vehicles;
        int four = extra / 2;
        int two = vehicles - four;
        return new int[]{two, four};
    }
}
