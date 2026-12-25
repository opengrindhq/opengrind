class Solution {
    public int distanceBetweenBusStops(int[] distance, int start, int destination) {
        int low = Math.min(start, destination), high = Math.max(start, destination);
        int oneWay = 0, total = 0;
        for (int i = 0; i < distance.length; i++) {
            total += distance[i];
            if (i >= low && i < high) oneWay += distance[i];
        }
        int otherWay = total - oneWay;
        return Math.min(oneWay, otherWay);
    }
}
