#include <algorithm>
#include <climits>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int minimumTime(vector<int>& nums1, vector<int>& nums2, int x) {
        int n = nums1.size();
        long long totalStart = 0, totalStep = 0;
        vector<pair<long long, long long>> items;  // (step, start), largest step first
        for (int i = 0; i < n; i++) {
            totalStart += nums1[i];
            totalStep += nums2[i];
            items.push_back({nums2[i], nums1[i]});
        }
        sort(items.rbegin(), items.rend());

        const long long NONE = LLONG_MIN / 4;
        auto bestSaving = [&](int t) {
            vector<long long> saving(t + 1, NONE);
            saving[0] = 0;
            for (const auto& item : items) {
                long long step = item.first, start = item.second;
                for (int j = t; j >= 1; j--) {
                    if (saving[j - 1] == NONE) continue;
                    long long gain = saving[j - 1] + start + step * (t - j + 1);
                    if (gain > saving[j]) saving[j] = gain;
                }
            }
            return *max_element(saving.begin(), saving.end());
        };
        auto enough = [&](int t) {
            return totalStart + t * totalStep - bestSaving(t) <= x;
        };

        if (enough(0)) return 0;
        if (!enough(n)) return -1;
        int low = 0, high = n;
        while (high - low > 1) {
            int mid = (low + high) / 2;
            if (enough(mid)) high = mid;
            else low = mid;
        }
        return high;
    }
};
