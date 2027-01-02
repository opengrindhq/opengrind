#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int fewestCoinsToAdd(vector<int>& coins, int target) {
        vector<int> ordered = coins;
        sort(ordered.begin(), ordered.end());
        // Every amount from 1 up to `reach` can be made.
        long long reach = 0;
        int added = 0;
        size_t i = 0;
        while (reach < target) {
            long long missing = reach + 1;
            long long coin;
            if (i < ordered.size() && ordered[i] <= missing) {
                coin = ordered[i];
                i++;
            } else {
                coin = missing;
                added++;
            }
            reach += coin;
        }
        return added;
    }
};
