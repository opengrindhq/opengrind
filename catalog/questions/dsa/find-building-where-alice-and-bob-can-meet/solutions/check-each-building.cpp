#include <vector>
using namespace std;

class Solution {
public:
    vector<int> leftmostBuildingQueries(vector<int>& heights, vector<vector<int>>& queries) {
        int n = heights.size();
        vector<int> answers;
        for (auto& query : queries) {
            int a = query[0], b = query[1];
            int answer = -1;
            for (int j = 0; j < n; j++) {
                bool reachesA = a == j || (a < j && heights[a] < heights[j]);
                bool reachesB = b == j || (b < j && heights[b] < heights[j]);
                if (reachesA && reachesB) {
                    answer = j;
                    break;
                }
            }
            answers.push_back(answer);
        }
        return answers;
    }
};
