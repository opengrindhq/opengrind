#include <algorithm>
#include <string>
#include <vector>
using namespace std;

// Joins two strings, reusing as much of the left one as the right one can share.
static string joinStrings(const string& left, const string& right) {
    if (left.find(right) != string::npos) return left;
    int longest = (int)min(left.size(), right.size());
    for (int k = longest; k > 0; k--) {
        if (left.compare(left.size() - k, k, right, 0, k) == 0)
            return left + right.substr(k);
    }
    return left + right;
}

class Solution {
public:
    string minimumString(string a, string b, string c) {
        vector<vector<string>> orders = {{a, b, c}, {a, c, b}, {b, a, c}, {b, c, a}, {c, a, b}, {c, b, a}};
        string best;
        bool found = false;
        for (auto& order : orders) {
            string pair = joinStrings(order[0], order[1]);
            string candidate = joinStrings(pair, order[2]);
            if (!found || candidate.size() < best.size() ||
                (candidate.size() == best.size() && candidate < best)) {
                best = candidate;
                found = true;
            }
        }
        return best;
    }
};
