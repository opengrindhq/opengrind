class Solution {
public:
    bool hasAlternatingBits(int n) {
        int shifted = n >> 1;         // every bit now sits under its right neighbour
        long long x = n ^ shifted;    // 1 where a bit differs from its left neighbour; the first bit always gives 1
        long long above = x + 1;      // if x is all ones, the carry clears every one of them
        long long shared = x & above; // 0 only when x is all ones
        return shared == 0;
    }
};
