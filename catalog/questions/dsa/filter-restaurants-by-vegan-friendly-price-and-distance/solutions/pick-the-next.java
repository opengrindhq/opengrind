class Solution {
    public int[] filterRestaurants(int[][] restaurants, int veganFriendly, int maxPrice, int maxDistance) {
        List<int[]> kept = new ArrayList<>();
        for (int[] r : restaurants) {
            boolean veganOk = veganFriendly == 0 || r[2] == 1;
            if (veganOk && r[3] <= maxPrice && r[4] <= maxDistance) kept.add(r);
        }

        int[] ids = new int[kept.size()];
        boolean[] taken = new boolean[kept.size()];
        for (int count = 0; count < ids.length; count++) {
            int best = -1;
            for (int i = 0; i < taken.length; i++) {
                if (taken[i]) continue;
                if (best == -1 || kept.get(i)[1] > kept.get(best)[1]
                    || (kept.get(i)[1] == kept.get(best)[1] && kept.get(i)[0] > kept.get(best)[0])) best = i;
            }
            taken[best] = true;
            int[] pick = kept.get(best);
            ids[count] = pick[0];
        }
        return ids;
    }
}
