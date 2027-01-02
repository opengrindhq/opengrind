class Solution {
    public int fewestCoinsToAdd(int[] coins, int target) {
        int[] ordered = coins.clone();
        Arrays.sort(ordered);
        // Every amount from 1 up to `reach` can be made.
        long reach = 0;
        int added = 0;
        int i = 0;
        while (reach < target) {
            long missing = reach + 1;
            long coin;
            if (i < ordered.length && ordered[i] <= missing) {
                coin = ordered[i];
                i++;
            } else {
                coin = missing;
                added++;
            }
            reach += coin;
        }
        return added;
    }
}
