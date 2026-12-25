class Solution {
    public int fillKnapsack(int m, int capacity, int[] weights, int[] colors) {
        List<List<Integer>> groups = new ArrayList<>();
        for (int c = 0; c < m; c++) groups.add(new ArrayList<>());
        for (int i = 0; i < weights.length; i++) {
            groups.get(colors[i] - 1).add(weights[i]);
        }
        return smallestRoom(groups, 0, capacity);
    }

    // The smallest room left once one stone of every color from this one on is picked, or -1 if none fits.
    private int smallestRoom(List<List<Integer>> groups, int color, int room) {
        if (color == groups.size()) return room;
        int smallest = -1;
        for (int w : groups.get(color)) {
            if (w > room) continue;
            int left = smallestRoom(groups, color + 1, room - w);
            if (left != -1 && (smallest == -1 || left < smallest)) smallest = left;
        }
        return smallest;
    }
}
