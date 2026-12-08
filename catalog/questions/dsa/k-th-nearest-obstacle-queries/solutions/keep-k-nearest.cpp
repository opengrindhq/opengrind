#include <cstdlib>
#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> resultsArray(vector<vector<int>>& queries, int k) {
        priority_queue<int> kept;  // largest distance on top
        vector<int> out;
        for (auto& q : queries) {
            kept.push(abs(q[0]) + abs(q[1]));
            if ((int)kept.size() > k) {
                kept.pop();  // drop the farthest of the k nearest
            }
            out.push_back((int)kept.size() == k ? kept.top() : -1);
        }
        return out;
    }
};
