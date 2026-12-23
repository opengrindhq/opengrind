#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> maximizeXor(vector<int>& nums, vector<vector<int>>& queries) {
        vector<int> answer;
        for (auto& query : queries) {
            int x = query[0], limit = query[1];
            int best = -1;
            for (int v : nums) {
                if (v <= limit) {
                    int result = v ^ x;
                    best = max(best, result);
                }
            }
            answer.push_back(best);
        }
        return answer;
    }
};
