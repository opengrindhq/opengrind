class Solution {
    public int minCars(int people, int[] capacities) {
        int[] sorted = capacities.clone();
        Arrays.sort(sorted);
        int cars = 0;
        long seated = 0;
        for (int i = sorted.length - 1; i >= 0 && seated < people; i--) {
            seated += sorted[i];
            cars++;
        }
        return cars;
    }
}
