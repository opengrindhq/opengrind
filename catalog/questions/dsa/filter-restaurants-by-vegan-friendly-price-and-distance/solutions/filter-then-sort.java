class Solution {
    public int[] filterRestaurants(int[][] restaurants, int veganFriendly, int maxPrice, int maxDistance) {
        List<int[]> kept = new ArrayList<>();
        for (int[] r : restaurants) {
            boolean veganOk = veganFriendly == 0 || r[2] == 1;
            if (veganOk && r[3] <= maxPrice && r[4] <= maxDistance) kept.add(r);
        }
        kept.sort((a, b) -> a[1] != b[1] ? b[1] - a[1] : b[0] - a[0]);
        int[] ids = new int[kept.size()];
        for (int i = 0; i < ids.length; i++) ids[i] = kept.get(i)[0];
        return ids;
    }
}
