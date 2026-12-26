class Solution {
    public int maximumBags(int[] capacity, int[] rocks, int additionalRocks) {
        // How many more rocks each bag needs to be full.
        int n = capacity.length;
        int[] gaps = new int[n];
        List<Integer> waiting = new ArrayList<>(); // the bags not filled yet
        for (int i = 0; i < n; i++) {
            gaps[i] = capacity[i] - rocks[i];
            waiting.add(i);
        }

        int left = additionalRocks;
        int full = 0;
        while (!waiting.isEmpty()) {
            // Look at every waiting bag to find the cheapest one to finish.
            int best = waiting.get(0);
            for (int bag : waiting) {
                if (gaps[bag] < gaps[best]) best = bag;
            }
            int gap = gaps[best];
            if (gap > left) break;
            left -= gap;
            full++;
            waiting.remove(Integer.valueOf(best));
        }
        return full;
    }
}
