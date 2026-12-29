class Solution {
    public int maxBoxes(int[] boxes, int[] warehouse) {
        int[] caps = new int[warehouse.length];
        int low = warehouse[0];
        for (int j = 0; j < warehouse.length; j++) {
            low = Math.min(low, warehouse[j]);
            caps[j] = low;
        }
        Arrays.sort(caps);
        int[] sortedBoxes = boxes.clone();
        Arrays.sort(sortedBoxes);
        int placed = 0;
        for (int cap : caps) {
            if (placed < sortedBoxes.length) {
                int box = sortedBoxes[placed];  // the smallest box left
                if (box <= cap) {
                    placed++;
                }
            }
        }
        return placed;
    }
}
