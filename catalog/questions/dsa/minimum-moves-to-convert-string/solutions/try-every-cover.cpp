#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int minimumMoves(string s) {
        int result = fewest(s);
        return result;
    }

private:
    // Fewest moves that turn every cell of `row` into O.
    int fewest(const string& row) {
        int n = row.size();
        size_t found = row.find('X');
        if (found == string::npos) return 0;
        int x = found;
        int best = n;
        // Every move that covers the first X and stays inside the string.
        for (int start = max(0, x - 2); start <= min(x, n - 3); start++) {
            string painted = row.substr(0, start) + "OOO" + row.substr(start + 3);
            int after = fewest(painted);  // moves still needed after this one
            int count = after + 1;
            best = min(best, count);
        }
        return best;
    }
};
