#include <algorithm>
#include <set>
#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int numSpecialEquivGroups(vector<string>& words) {
        set<pair<string, string>> keys;
        for (const string& w : words) {
            string even, odd;
            for (size_t i = 0; i < w.size(); i++) {
                (i % 2 == 0 ? even : odd) += w[i];
            }
            sort(even.begin(), even.end());
            sort(odd.begin(), odd.end());
            keys.insert({even, odd});
        }
        return (int)keys.size();
    }
};
