class Solution {
    public int countRoutes(int[] locations, int start, int finish, int fuel) {
        return (int) (walks(locations, finish, start, fuel) % 1_000_000_007L);
    }

    private long walks(int[] locations, int finish, int city, int fuelLeft) {
        long total = (city == finish) ? 1 : 0; // the route that stops here
        for (int other = 0; other < locations.length; other++) {
            int cost = Math.abs(locations[city] - locations[other]);
            if (other != city && cost <= fuelLeft) {
                total += walks(locations, finish, other, fuelLeft - cost);
            }
        }
        return total;
    }
}
