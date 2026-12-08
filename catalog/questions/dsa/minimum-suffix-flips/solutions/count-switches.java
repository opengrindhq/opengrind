class Solution {
    public int minFlips(String target) {
        int flips = 0;
        char previous = '0'; // s starts as all zeros
        for (char bit : target.toCharArray()) {
            if (bit != previous) {
                flips++;
                previous = bit;
            }
        }
        return flips;
    }
}
