#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int longestDecomposition(string text) {
        return mostPieces(text);
    }

private:
    int mostPieces(const string& rest) {
        int length = rest.size();
        if (length == 0) {
            return 0;
        }
        int best = 1;  // keep the rest whole
        for (int size = 1; size <= length / 2; size++) {
            string first = rest.substr(0, size);
            string last = rest.substr(length - size);
            if (first == last) {
                string middle = rest.substr(size, length - 2 * size);
                int inside = mostPieces(middle);
                int pieces = inside + 2;
                best = max(best, pieces);
            }
        }
        return best;
    }
};
