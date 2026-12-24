class Solution {
    public int minFlipsMonoIncr(String s) {
        int flips = 0;  // fewest flips that leave the part read so far in order
        int ones = 0;  // the 1s read so far
        for (int i = 0; i < s.length(); i++) {
            if (s.charAt(i) == '1') {
                ones++;  // a 1 can stay where it is at no cost
            } else {
                int flipThis = flips + 1;  // this 0 becomes a 1, on top of the best so far
                int keepThis = ones;  // this 0 stays, so every earlier 1 becomes a 0
                flips = Math.min(flipThis, keepThis);
            }
        }
        return flips;
    }
}
