#include <algorithm>
#include <climits>
#include <string>
using namespace std;

class Solution {
    string s;
    int n = 0;

    // Letters to change to make this piece a palindrome: one for each mirror pair that differs.
    int changes(const string& piece) {
        int count = 0;
        int i = 0, j = (int)piece.size() - 1;
        while (i < j) {
            if (piece[i] != piece[j]) count += 1;
            i += 1;
            j -= 1;
        }
        return count;
    }

    // Fewest changes to cut s from start into this many pieces, trying every place to end the first one.
    int fewest(int start, int pieces) {
        if (pieces == 1) return changes(s.substr(start));
        int best = INT_MAX;
        for (int end = start + 1; end <= n - pieces + 1; end++) {
            string piece = s.substr(start, end - start);
            int price = changes(piece);
            int rest = fewest(end, pieces - 1);
            int total = price + rest;
            best = min(best, total);
        }
        return best;
    }

public:
    int palindromePartition(string s, int k) {
        this->s = s;
        n = s.size();
        return fewest(0, k);
    }
};
