#include <cstdlib>
#include <vector>
using namespace std;

class Solution {
public:
    vector<bool> connectedQueries(vector<int>& positions, int threshold, vector<vector<int>>& queries) {
        int n = positions.size();
        vector<int> group(n, -1);
        int groups = 0;
        for (int start = 0; start < n; start++) {
            if (group[start] != -1) continue;
            group[start] = groups;
            vector<int> waiting = {start};
            while (!waiting.empty()) {
                int node = waiting.back();
                waiting.pop_back();
                int here = positions[node];
                vector<int> found;
                for (int other = 0; other < n; other++) {
                    int distance = abs(positions[other] - here);
                    if (distance <= threshold && group[other] == -1) {
                        group[other] = groups;
                        found.push_back(other);
                    }
                }
                waiting.insert(waiting.end(), found.begin(), found.end());
            }
            groups++;
        }
        vector<bool> answer;
        for (auto& query : queries) answer.push_back(group[query[0]] == group[query[1]]);
        return answer;
    }
};
