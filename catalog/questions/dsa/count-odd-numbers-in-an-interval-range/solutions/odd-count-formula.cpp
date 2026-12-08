class Solution {
public:
    int countOdds(int low, int high) {
        // Odd numbers from 0 up to x are (x + 1) / 2. Take that up to high, and remove the ones up to low - 1.
        return (high + 1) / 2 - low / 2;
    }
};
