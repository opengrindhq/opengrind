#include <vector>
using namespace std;

class Solution {
public:
    vector<int> maximumSumQueries(vector<int>& nums1, vector<int>& nums2, vector<vector<int>>& queries) {
        vector<int> answer;
        for (const auto& query : queries) {
            int x = query[0], y = query[1];
            int best = -1;
            for (size_t j = 0; j < nums1.size(); j++) {
                int a = nums1[j], b = nums2[j];
                if (a >= x && b >= y && a + b > best) {
                    best = a + b;
                }
            }
            answer.push_back(best);
        }
        return answer;
    }
};
