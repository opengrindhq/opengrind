#include <vector>
using namespace std;

class Solution {
public:
    vector<bool> canEat(vector<int>& candiesCount, vector<vector<int>>& queries) {
        vector<long long> prefix = {0};  // prefix[t] is how many candies come before type t
        for (size_t i = 0; i < candiesCount.size(); i++) {
            long long before = prefix[i];
            long long through = before + candiesCount[i];
            prefix.push_back(through);
        }
        vector<bool> answer;
        for (auto& query : queries) {
            int favoriteType = query[0];
            long long favoriteDay = query[1], dailyCap = query[2];
            long long first = prefix[favoriteType];
            long long after = prefix[favoriteType + 1];  // the next type starts here
            long long last = after - 1;
            long long nearest = favoriteDay;  // one candy a day
            long long furthest = (favoriteDay + 1) * dailyCap - 1;  // the full cap every day
            answer.push_back(nearest <= last && first <= furthest);
        }
        return answer;
    }
};
