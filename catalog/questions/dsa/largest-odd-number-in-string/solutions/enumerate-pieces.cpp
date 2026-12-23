#include <string>
using namespace std;

class Solution {
    // The piece without its leading zeros, so longer means larger.
    string strip(const string& piece) {
        size_t start = piece.find_first_not_of('0');
        return start == string::npos ? "" : piece.substr(start);
    }

public:
    string largestOddNumber(string num) {
        string best = "";
        int n = num.size();
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j <= n; j++) {
                string piece = num.substr(i, j - i);
                if ((piece.back() - '0') % 2 == 0) continue;
                string value = strip(piece);
                string bestValue = strip(best);
                bool larger = value.size() != bestValue.size() ? value.size() > bestValue.size()
                                                               : value > bestValue;
                if (larger) best = piece;
            }
        }
        return best;
    }
};
