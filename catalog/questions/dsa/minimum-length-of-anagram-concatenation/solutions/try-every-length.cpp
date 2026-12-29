#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int minAnagramLength(string s) {
        int n = s.size();
        for (int length = 1; length <= n; length++) {
            if (n % length != 0) continue;
            // Sort each piece and compare it with the sorted first piece.
            string first = s.substr(0, length);
            sort(first.begin(), first.end());
            bool ok = true;
            for (int start = length; start < n && ok; start += length) {
                string piece = s.substr(start, length);
                sort(piece.begin(), piece.end());
                ok = (piece == first);
            }
            if (ok) return length;
        }
        return n;
    }
};
