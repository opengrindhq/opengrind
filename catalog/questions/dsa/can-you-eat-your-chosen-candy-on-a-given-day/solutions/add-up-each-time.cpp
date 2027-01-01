#include <vector>
using namespace std;

class Solution {
public:
    vector<bool> canEat(vector<int>& candiesCount, vector<vector<int>>& queries) {
        vector<bool> answer;
        for (auto& query : queries) {
            int favoriteType = query[0];
            long long favoriteDay = query[1], dailyCap = query[2];
            long long first = 0;
            for (int i = 0; i < favoriteType; i++) {
                first += candiesCount[i];
            }
            long long last = first + candiesCount[favoriteType] - 1;
            long long nearest = favoriteDay;  // one candy a day
            long long furthest = (favoriteDay + 1) * dailyCap - 1;  // the full cap every day
            answer.push_back(nearest <= last && first <= furthest);
        }
        return answer;
    }
};
