class Solution {
    public int maximumUnits(int[][] boxTypes, int truckSize) {
        // Every box takes the same room, so the types with the most units per box go first.
        int[][] ordered = boxTypes.clone();
        Arrays.sort(ordered, (a, b) -> b[1] - a[1]);
        int total = 0, loaded = 0;
        for (int[] box : ordered) {
            int count = box[0], units = box[1];
            int room = truckSize - loaded;
            int take = Math.min(count, room);
            int gain = take * units;
            total += gain;
            loaded += take;
            if (loaded == truckSize) {
                break;
            }
        }
        return total;
    }
}
