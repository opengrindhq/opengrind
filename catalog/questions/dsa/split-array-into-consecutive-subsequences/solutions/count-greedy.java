class Solution {
    public boolean isPossible(int[] nums) {
        Map<Integer, Integer> unused = new HashMap<>();
        Map<Integer, Integer> runsEnding = new HashMap<>();  // how many runs end at each value; every one already has three numbers
        for (int x : nums) unused.merge(x, 1, Integer::sum);
        for (int x : nums) {
            int left = unused.get(x);
            if (left == 0) continue;  // every copy is already booked by a run that started earlier
            unused.merge(x, -1, Integer::sum);
            int before = x - 1;
            int end;
            if (runsEnding.getOrDefault(before, 0) > 0) {  // join a run
                runsEnding.merge(before, -1, Integer::sum);
                end = x;
            } else {  // start a run, and book the two numbers it needs
                int middle = x + 1;
                end = x + 2;
                if (unused.getOrDefault(middle, 0) == 0 || unused.getOrDefault(end, 0) == 0) return false;
                unused.merge(middle, -1, Integer::sum);
                unused.merge(end, -1, Integer::sum);
            }
            runsEnding.merge(end, 1, Integer::sum);
        }
        return true;
    }
}
