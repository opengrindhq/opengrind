class Solution {
    public int[] lastVisitedIntegers(int[] nums) {
        List<Integer> seen = new ArrayList<>();  // positives in arrival order, so the newest is last
        List<Integer> ans = new ArrayList<>();
        int dashes = 0;  // -1s in the current run
        for (int x : nums) {
            if (x == -1) {
                dashes++;
                int place = seen.size() - dashes;  // where the answer sits in seen, if it exists
                int answer = place >= 0 ? seen.get(place) : -1;
                ans.add(answer);
            } else {
                seen.add(x);
                dashes = 0;
            }
        }
        int[] out = new int[ans.size()];
        for (int i = 0; i < out.length; i++) {
            out[i] = ans.get(i);
        }
        return out;
    }
}
