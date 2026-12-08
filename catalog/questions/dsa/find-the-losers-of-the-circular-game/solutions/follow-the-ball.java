class Solution {
    public List<Integer> circularGameLosers(int n, int k) {
        boolean[] received = new boolean[n];
        int pos = 0;
        received[pos] = true;
        for (int turn = 1; ; turn++) {
            pos = (pos + turn * k) % n;
            if (received[pos]) break;
            received[pos] = true;
        }
        List<Integer> losers = new ArrayList<>();
        for (int i = 0; i < n; i++) {
            if (!received[i]) losers.add(i + 1);
        }
        return losers;
    }
}
