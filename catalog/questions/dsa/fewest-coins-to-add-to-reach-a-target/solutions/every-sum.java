class Solution {
    public int fewestCoinsToAdd(int[] coins, int target) {
        // `sums` holds every total from 0 to target that some group of the coins makes.
        Set<Integer> sums = new HashSet<>();
        sums.add(0);
        int missing = 1;
        int added = 0;
        int i = 0;
        while (i < coins.length || missing <= target) {
            int coin;
            if (i < coins.length) {
                coin = coins[i];
                i++;
            } else {
                coin = missing;
                added++;
            }
            List<Integer> fresh = new ArrayList<>();
            for (int s : sums) {
                if (s + coin <= target) fresh.add(s + coin);
            }
            sums.addAll(fresh);
            while (sums.contains(missing)) missing++;
        }
        return added;
    }
}
