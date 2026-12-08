class Solution {
public:
    int kthGrammar(int n, int k) {
        // Position k in row n comes from position (k + 1) / 2 in row n - 1.
        // An even position is the opposite of its source; an odd one is a copy.
        int flips = 0;
        while (n > 1) {
            if (k % 2 == 0) flips ^= 1;
            k = (k + 1) / 2;
            n--;
        }
        return flips;
    }
};
