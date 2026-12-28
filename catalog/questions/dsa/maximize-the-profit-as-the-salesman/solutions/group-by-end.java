class Solution {
    public int maximizeTheProfit(int n, int[][] offers) {
        List<List<int[]>> endingAt = new ArrayList<>(); // endingAt.get(h): the offers whose last house is h
        for (int i = 0; i < n; i++) {
            endingAt.add(new ArrayList<>());
        }
        for (int[] offer : offers) {
            endingAt.get(offer[1]).add(new int[] {offer[0], offer[2]});
        }
        int[] best = new int[n + 1]; // best[k]: the most gold from the first k houses
        for (int end = 0; end < n; end++) {
            best[end + 1] = best[end]; // no accepted offer ends at this house
            for (int[] item : endingAt.get(end)) {
                int start = item[0], gold = item[1];
                int take = best[start] + gold; // the houses before this offer, then the offer
                best[end + 1] = Math.max(best[end + 1], take);
            }
        }
        return best[n];
    }
}
