#include <string>
using namespace std;

class Solution {
    bool fits(const string& piece, int budget) {
        // An empty piece or a single letter already reads the same both ways.
        int size = piece.size();
        if (size <= 1) return true;
        char first = piece.front(), last = piece.back();
        // The two ends are partners: both stay, for free.
        if (first == last) return fits(piece.substr(1, size - 2), budget);
        if (budget == 0) return false;
        // The ends can't both stay. Remove the first, or else the last.
        if (fits(piece.substr(1), budget - 1)) return true;
        return fits(piece.substr(0, size - 1), budget - 1);
    }

public:
    bool isKPalindrome(string s, int k) {
        return fits(s, k);
    }
};
