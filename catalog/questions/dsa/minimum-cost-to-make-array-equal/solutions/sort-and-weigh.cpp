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
            running += item.second;  // the prices at or below this value
            long long above = total - running;  // the prices above it
            // One step up would cost `running` more and save `above`.
            if (running >= above) {
                target = item.first;
                break;
            }
        }
        long long answer = 0;
        for (auto& item : items) {
            long long distance = llabs(item.first - target);
            long long piece = item.second * distance;
            answer += piece;
        }
        return answer;
    }
};
