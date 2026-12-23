class Solution {
    public int findMinArrowShots(int[][] points) {
        List<int[]> remaining = Arrays.asList(points);
        int arrows = 0;
        while (!remaining.isEmpty()) {
            // Read every balloon left to find the one that ends first.
            int[] first = remaining.get(0);
            for (int[] balloon : remaining) {
                if (balloon[1] < first[1]) {
                    first = balloon;
                }
            }
            int shot = first[1];
            List<int[]> burst = new ArrayList<>();
            List<int[]> kept = new ArrayList<>();
            for (int[] balloon : remaining) {
                if (balloon[0] <= shot && shot <= balloon[1]) {
                    burst.add(balloon);
                } else {
                    kept.add(balloon);
                }
            }
            remaining = kept;
            arrows++;
        }
        return arrows;
    }
}
