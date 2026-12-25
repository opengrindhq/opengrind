#include <vector>
using namespace std;

class Solution {
public:
    vector<int> maximumBeauty(vector<vector<int>>& items, vector<int>& queries) {
        vector<int> answer;
        for (int budget : queries) {
            int best = 0;
            for (const auto& item : items) {
                int price = item[0], beauty = item[1];
                if (price <= budget && beauty > best) best = beauty;
            }
            answer.push_back(best);
        }
        return answer;
    }
};
