#include <string>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countAdjacentPairs(vector<string>& strings) {
        vector<int> out;
        for (const string& s : strings) {
            unordered_set<string> pairs;  // a new set for each string
            for (size_t i = 0; i + 1 < s.size(); i++) {
                string pair = s.substr(i, 2);
                pairs.insert(pair);  // a repeat changes nothing
            }
            out.push_back((int)pairs.size());
        }
        return out;
    }
};
