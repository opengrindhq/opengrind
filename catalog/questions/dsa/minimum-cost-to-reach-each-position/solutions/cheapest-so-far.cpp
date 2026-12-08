#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> minCosts(vector<int>& cost) {
        vector<int> answer;
        int best = cost[0];
        for (int fee : cost) {
            best = min(best, fee);
            answer.push_back(best);
        }
        return answer;
    }
};
