#include <algorithm>
#include <set>
#include <vector>
using namespace std;

class Solution {
public:
    int sumOfPowers(vector<int>& nums, int k) {
        const long long MOD = 1000000007LL;
        vector<long long> a(nums.begin(), nums.end());
        sort(a.begin(), a.end());
        int n = a.size();
        set<long long> gaps;
        for (int i = 0; i < n; i++)
            for (int j = i + 1; j < n; j++)
                if (a[j] > a[i]) gaps.insert(a[j] - a[i]);
        long long total = 0, prevGap = 0;
        for (long long t : gaps) {
            vector<int> lim(n);
            for (int j = 0; j < n; j++)
                lim[j] = int(upper_bound(a.begin(), a.end(), a[j] - t) - a.begin()) - 1;
            vector<long long> ways(n, 1);
            for (int step = 0; step < k - 1; step++) {
                vector<long long> pref(n + 1, 0);
                for (int i = 0; i < n; i++) pref[i + 1] = (pref[i] + ways[i]) % MOD;
                for (int j = 0; j < n; j++) ways[j] = lim[j] >= 0 ? pref[lim[j] + 1] : 0;
            }
            long long count = 0;
            for (long long w : ways) count = (count + w) % MOD;
            total = (total + ((t - prevGap) % MOD) * count) % MOD;
            prevGap = t;
        }
        return int(total);
    }
};
