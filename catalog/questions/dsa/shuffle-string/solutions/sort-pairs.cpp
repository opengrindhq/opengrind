#include <algorithm>
#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    string restoreString(string s, vector<int>& indices) {
        // Each pair is a new position and its letter, so sorting puts the positions in order.
        vector<pair<int, char>> pairs;
        for (size_t i = 0; i < s.size(); i++) {
            pairs.push_back({indices[i], s[i]});
        }
        sort(pairs.begin(), pairs.end());
        string out;
        for (size_t i = 0; i < pairs.size(); i++) {
            char letter = pairs[i].second;
            out += letter;
        }
        return out;
    }
};
