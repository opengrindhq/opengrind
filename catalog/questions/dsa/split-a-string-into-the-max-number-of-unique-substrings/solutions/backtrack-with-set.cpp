#include <algorithm>
#include <set>
#include <string>
using namespace std;

class Solution {
public:
    int maxUniqueSplit(string s) {
        best = 0;
        seen.clear();
        extend(s, 0, 0);
        return best;
    }

private:
    int best = 0;
    set<string> seen;

    void extend(const string& s, int start, int pieces) {
        int left = (int)s.size() - start;  // letters still to cut
        if (left == 0) {
            best = max(best, pieces);
            return;
        }
        for (int end = start + 1; end <= (int)s.size(); end++) {
            string piece = s.substr(start, end - start);
            if (seen.count(piece)) continue;
            seen.insert(piece);
            extend(s, end, pieces + 1);
            seen.erase(piece);
        }
    }
};
