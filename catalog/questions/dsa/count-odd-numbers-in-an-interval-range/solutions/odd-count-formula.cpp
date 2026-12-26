class Solution {
public:
    int countOdds(int low, int high) {
        // From 0 to high there are high + 1 numbers. Pair each even one with the odd one after it: one odd to a pair.
        int up_to_high = (high + 1) / 2;
        // From 0 to low - 1 there are low numbers. One left over is always even, so rounding down is safe.
        int below_low = low / 2;
        int answer = up_to_high - below_low;
        return answer;
    }
};
