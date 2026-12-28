class Solution {
    public boolean xorGame(int[] nums) {
        int size = nums.length;
        int total = 0;
        for (int x : nums) total ^= x;
        if (total == 0) return true;

        boolean[] erased = new boolean[size];
        for (int turn = 0; ; turn++) {
            String player = turn % 2 == 0 ? "Alice" : "Bob";
            int safe = -1;
            for (int i = 0; i < size; i++) {
                if (erased[i]) continue;
                int left = total ^ nums[i];
                if (left != 0 && safe == -1) safe = i;
            }
            if (safe == -1) return player.equals("Bob");
            int pick = nums[safe];
            erased[safe] = true;
            total ^= pick;
        }
    }
}
