#include <algorithm>
#include <string>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    string smallestMaxIndegreeNode(vector<vector<string>>& edges) {
        unordered_map<string, int> count;
        for (auto& e : edges) count[e[1]]++;
        int top = 0;
        for (auto& p : count) top = max(top, p.second);
        string best;
        bool found = false;
        for (auto& p : count) {
            if (p.second == top && (!found || p.first < best)) {
                best = p.first;
                found = true;
            }
        }
        return best;
    }
};
