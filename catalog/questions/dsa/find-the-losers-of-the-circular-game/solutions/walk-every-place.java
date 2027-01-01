class Solution {
    public List<Integer> circularGameLosers(int n, int k) {
        List<Integer> caught = new ArrayList<>();
        caught.add(1);
        int holder = 1;
        for (int turn = 1; ; turn++) {
            int places = turn * k;
            for (int step = 0; step < places; step++) {
                holder++;
                if (holder > n) holder = 1;
            }
            if (caught.contains(holder)) break;
            caught.add(holder);
        }
        List<Integer> losers = new ArrayList<>();
        for (int friend = 1; friend <= n; friend++) {
            if (!caught.contains(friend)) losers.add(friend);
        }
        return losers;
    }
}
