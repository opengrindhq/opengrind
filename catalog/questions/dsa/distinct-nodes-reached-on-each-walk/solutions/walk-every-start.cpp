#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> countVisitedNodes(vector<int>& edges) {
        vector<int> answer;
        for (int start = 0; start < (int)edges.size(); start++) {
            unordered_set<int> seen;
            int node = start;
            while (seen.count(node) == 0) {
                seen.insert(node);
                node = edges[node];
            }
            answer.push_back(seen.size());
        }
        return answer;
    }
};
