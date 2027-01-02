#include <vector>
using namespace std;

class Solution {
public:
    vector<int> maxCoins(vector<int>& heroes, vector<int>& monsters, vector<int>& coins) {
        vector<int> answer;
        for (int hero : heroes) {
            int total = 0;
            for (size_t i = 0; i < monsters.size(); i++) {
                int power = monsters[i], reward = coins[i];
                if (power <= hero) total += reward;
            }
            answer.push_back(total);
        }
        return answer;
    }
};
