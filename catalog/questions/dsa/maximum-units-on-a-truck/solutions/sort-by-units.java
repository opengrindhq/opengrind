class Solution {
    public int maximumUnits(int[][] boxTypes, int truckSize) {
        // Every box takes the same room, so the types with the most units per box go first.
        Arrays.sort(boxTypes, (a, b) -> b[1] - a[1]);
        int total = 0, room = truckSize;
        for (int[] box : boxTypes) {
            int take = Math.min(box[0], room);
            total += take * box[1];
            room -= take;
            if (room == 0) {
                break;
            }
        }
        return total;
    }
}
