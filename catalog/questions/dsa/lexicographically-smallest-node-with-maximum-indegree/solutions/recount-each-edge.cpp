#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    string smallestMaxIndegreeNode(vector<vector<string>>& edges) {
        string best;
        int bestCount = 0;
        for (auto& edge : edges) {
            const string& target = edge[1];
            int indegree = 0;
            for (auto& other : edges) {  // read every edge again, just for this target
                const string& end = other[1];
                if (end == target) indegree++;
            }
            if (indegree > bestCount || (indegree == bestCount && target < best)) {
                best = target;
                bestCount = indegree;
            }
        }
        return best;
    }
};
