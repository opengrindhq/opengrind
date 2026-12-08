#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countAdjacentPairs(vector<string>& strings) {
        vector<int> out;
        for (const string& s : strings) {
            unordered_set<string> pairs;
            for (size_t i = 0; i + 1 < s.size(); i++) {
                pairs.insert(s.substr(i, 2));
            }
            out.push_back((int)pairs.size());
        }
        return out;
    }
};
