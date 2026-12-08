#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    int editDistance(const string& a, const string& b) {
        vector<int> prev(b.size() + 1), cur(b.size() + 1);
        for (size_t j = 0; j <= b.size(); j++) prev[j] = (int)j;
        for (size_t i = 1; i <= a.size(); i++) {
            cur[0] = (int)i;
            for (size_t j = 1; j <= b.size(); j++) {
                int subst = prev[j - 1] + (a[i - 1] != b[j - 1]);
                cur[j] = min({prev[j] + 1, cur[j - 1] + 1, subst});
            }
            swap(prev, cur);
        }
        return prev[b.size()];
    }

    string closestWord(string query, vector<string>& words) {
        string best;
        int bestDist = -1;
        for (string& w : words) {
            int d = editDistance(query, w);
            if (bestDist < 0 || d < bestDist || (d == bestDist && w < best)) {
                best = w;
                bestDist = d;
            }
        }
        return best;
    }
};
