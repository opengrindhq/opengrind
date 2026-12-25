#include <unordered_map>
#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> queryResults(int limit, vector<vector<int>>& queries) {
        unordered_map<int, int> colorOf;  // ball -> the color it wears now
        vector<int> result;
        for (const auto& q : queries) {
            int ball = q[0], color = q[1];
            colorOf[ball] = color;
            // Read every painted ball again after each query.
            unordered_set<int> distinct;
            for (const auto& entry : colorOf) distinct.insert(entry.second);
            result.push_back((int)distinct.size());
        }
        return result;
    }
};
