#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int fewestCoinsToAdd(vector<int>& coins, int target) {
        sort(coins.begin(), coins.end());
        long long reach = 0;
        int added = 0;
        size_t i = 0;
        while (reach < target) {
            if (i < coins.size() && coins[i] <= reach + 1) {
                reach += coins[i];
                i++;
            } else {
                reach += reach + 1;
                added++;
            }
        }
        return added;
    }
};
