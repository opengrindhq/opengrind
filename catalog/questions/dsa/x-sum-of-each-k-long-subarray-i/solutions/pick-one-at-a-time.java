class Solution {
    public int[] findXSum(int[] nums, int k, int x) {
        int[] answer = new int[nums.length - k + 1];
        for (int start = 0; start < answer.length; start++) {
            int[] window = Arrays.copyOfRange(nums, start, start + k);
            List<Integer> kept = new ArrayList<>();
            int total = 0;
            for (int pick = 0; pick < x; pick++) {
                int[] copies = new int[k];
                int best = 0;
                int most = 0;
                for (int i = 0; i < k; i++) {
                    if (kept.contains(window[i])) {
                        continue;
                    }
                    for (int other : window) {
                        if (other == window[i]) {
                            copies[i]++;
                        }
                    }
                    // More copies win; on a tie, the bigger value wins.
                    if (copies[i] > most || (copies[i] == most && window[i] > best)) {
                        best = window[i];
                        most = copies[i];
                    }
                }
                if (most == 0) {
                    break; // every value is kept already
                }
                kept.add(best);
                total += best * most;
            }
            answer[start] = total;
        }
        return answer;
    }
}
