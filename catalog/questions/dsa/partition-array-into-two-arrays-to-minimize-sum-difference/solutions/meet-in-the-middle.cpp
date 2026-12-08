#include <algorithm>
#include <vector>
using namespace std;

// groups[c] holds the sums of every subset of part that uses exactly c numbers, sorted.
static vector<vector<long long>> sumsBySize(const vector<int>& part) {
    int m = part.size();
    vector<vector<long long>> groups(m + 1);
    for (int mask = 0; mask < (1 << m); mask++) {
        long long s = 0;
        int size = 0;
        for (int i = 0; i < m; i++) {
            if (mask >> i & 1) {
                s += part[i];
                size++;
            }
        }
        groups[size].push_back(s);
    }
    for (auto& g : groups) sort(g.begin(), g.end());
    return groups;
}

class Solution {
public:
    int minimumDifference(vector<int>& nums) {
        long long total = 0;
        for (int x : nums) total += x;
        int half = nums.size() / 2;
        vector<vector<long long>> left = sumsBySize(vector<int>(nums.begin(), nums.begin() + half));
        vector<vector<long long>> right = sumsBySize(vector<int>(nums.begin() + half, nums.end()));
        long long best = -1;
        for (int k = 0; k <= half; k++) {
            const vector<long long>& partners = right[half - k];
            for (long long a : left[k]) {
                long long t = total - 2 * a;
                // ceil(t / 2), which also works for negative t.
                long long need = t >= 0 ? (t + 1) / 2 : -((-t) / 2);
                int i = lower_bound(partners.begin(), partners.end(), need) - partners.begin();
                for (int j = i - 1; j <= i; j++) {
                    if (j >= 0 && j < (int)partners.size()) {
                        long long gap = t - 2 * partners[j];
                        if (gap < 0) gap = -gap;
                        if (best < 0 || gap < best) best = gap;
                    }
                }
            }
        }
        return (int)best;
    }
};
