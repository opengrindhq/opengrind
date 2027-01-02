#include <cstdlib>
#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> resultsArray(vector<vector<int>>& queries, int k) {
        priority_queue<int> kept;  // a max-heap: the farthest on top
        vector<int> out;
        for (auto& q : queries) {
            int distance = abs(q[0]) + abs(q[1]);
            kept.push(distance);
            if ((int)kept.size() > k) {
                kept.pop();  // one too many, so the farthest leaves
            }
            int answer = (int)kept.size() == k ? kept.top() : -1;
            out.push_back(answer);
        }
        return out;
    }
};
