#include <vector>
#include <algorithm>
using namespace std;

class Solution {
public:
    vector<int> maxGeneticDifference(vector<int>& parents, vector<vector<int>>& queries) {
        vector<int> answers;
        for (auto &query : queries) {
            int node = query[0], val = query[1];
            int best = 0;
            int climb = node;
            while (climb != -1) {
                int p = climb;
                int diff = val ^ p;
                best = max(best, diff);
                climb = parents[p];
            }
            answers.push_back(best);
        }
        return answers;
    }
};
