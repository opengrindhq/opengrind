class Solution {
    public int[][] snipingDetection(int[] user_ids, int[] timestamps, int k, int w) {
        int n = user_ids.length;
        int[][] out = new int[n][2];
        for (int i = 0; i < n; i++) {
            int uid = user_ids[i];
            int t = timestamps[i];
            Map<Integer, Integer> counts = new HashMap<>(); // user -> their bids that count now
            int oldest = i + 1;
            while (oldest > 0 && t - timestamps[oldest - 1] < w) {
                oldest--;
                counts.merge(user_ids[oldest], 1, Integer::sum);
            }
            int smallest = -1;
            for (Map.Entry<Integer, Integer> entry : counts.entrySet()) {
                int user = entry.getKey();
                int count = entry.getValue();
                if (count >= k && (smallest == -1 || user < smallest)) smallest = user;
            }
            int qualifies = counts.get(uid) >= k ? 1 : 0;
            out[i][0] = qualifies;
            out[i][1] = smallest;
        }
        return out;
    }
}
