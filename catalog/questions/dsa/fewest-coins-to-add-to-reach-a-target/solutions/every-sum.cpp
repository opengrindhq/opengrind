#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int fewestCoinsToAdd(vector<int>& coins, int target) {
        // `sums` holds every total from 0 to target that some group of the coins makes.
        unordered_set<int> sums = {0};
        int missing = 1;
        int added = 0;
        size_t i = 0;
        while (i < coins.size() || missing <= target) {
            int coin;
            if (i < coins.size()) {
                coin = coins[i];
                i++;
            } else {
                coin = missing;
                added++;
            }
            vector<int> fresh;
            for (int s : sums) {
                if (s + coin <= target) fresh.push_back(s + coin);
            }
            sums.insert(fresh.begin(), fresh.end());
            while (sums.count(missing)) missing++;
        }
        return added;
    }
};
