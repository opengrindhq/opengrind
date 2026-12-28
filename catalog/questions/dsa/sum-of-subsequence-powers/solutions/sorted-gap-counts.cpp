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
            // Just before a[j] in a group comes a value of at most highest. Those are a prefix of a, up to lim[j].
            vector<int> lim(n);
            for (int j = 0; j < n; j++) {
                long long highest = a[j] - t;
                lim[j] = int(upper_bound(a.begin(), a.end(), highest) - a.begin()) - 1;
            }
            vector<long long> ways(n, 1);
            for (int size = 2; size <= k; size++) {
                vector<long long> shorter = ways;
                vector<long long> pref(n + 1, 0);
                for (int i = 0; i < n; i++) pref[i + 1] = (pref[i] + shorter[i]) % MOD;
                for (int j = 0; j < n; j++) ways[j] = lim[j] >= 0 ? pref[lim[j] + 1] : 0;
            }
            long long count = 0;
            for (long long w : ways) count = (count + w) % MOD;
            long long rise = t - prevGap;
            long long added = rise * count % MOD;
            total = (total + added) % MOD;
            prevGap = t;
        }
        return int(total);
    }
};
