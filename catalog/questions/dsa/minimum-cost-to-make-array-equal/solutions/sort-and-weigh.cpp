#include <algorithm>
#include <cstdlib>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    long long minCost(vector<int>& nums, vector<int>& cost) {
        vector<pair<int, int>> items;
        long long total = 0;
        for (size_t i = 0; i < nums.size(); i++) {
            items.push_back(make_pair(nums[i], cost[i]));
            total += cost[i];
        }
        sort(items.begin(), items.end());
        long long running = 0;
        long long target = items[0].first;
        for (auto& item : items) {
            running += item.second;
            if (2 * running >= total) {
                target = item.first;
                break;
            }
        }
        long long answer = 0;
        for (auto& item : items) {
            answer += (long long)item.second * llabs((long long)item.first - target);
        }
        return answer;
    }
};
