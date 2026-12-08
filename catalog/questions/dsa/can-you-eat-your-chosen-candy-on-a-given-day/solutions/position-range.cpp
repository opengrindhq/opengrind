#include <vector>
using namespace std;

class Solution {
public:
    vector<bool> canEat(vector<int>& candiesCount, vector<vector<int>>& queries) {
        vector<long long> prefix(candiesCount.size() + 1, 0);
        for (size_t i = 0; i < candiesCount.size(); i++) {
            prefix[i + 1] = prefix[i] + candiesCount[i];
        }
        vector<bool> answer;
        for (auto& q : queries) {
            long long day = q[1], cap = q[2];
            long long first = prefix[q[0]];
            long long last = prefix[q[0] + 1] - 1;
            answer.push_back(day <= last && first <= (day + 1) * cap - 1);
        }
        return answer;
    }
};
