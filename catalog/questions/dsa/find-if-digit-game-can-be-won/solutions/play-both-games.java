class Solution {
    public boolean canAliceWin(int[] nums) {
        boolean canWin = false;
        for (boolean takesSingles : new boolean[]{true, false}) {  // one game for each choice Alice has
            int alice = 0, bob = 0;
            for (int x : nums) {
                boolean isSingle = x < 10;
                if (isSingle == takesSingles) {
                    alice += x;
                } else {
                    bob += x;
                }
            }
            if (alice > bob) {
                canWin = true;
            }
        }
        return canWin;
    }
}
