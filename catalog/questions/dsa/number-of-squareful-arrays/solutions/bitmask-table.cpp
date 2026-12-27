#include <cmath>
#include <map>
#include <vector>
using namespace std;

class Solution {
public:
    int numSquarefulPerms(vector<int>& nums) {
        int n = nums.size();
        auto isSquare = [](long long s) {
            long long r = (long long)sqrt((double)s);
            while (r * r > s) r--;
            while ((r + 1) * (r + 1) <= s) r++;
            return r * r == s;
        };
        vector<vector<long long>> sums(n, vector<long long>(n));
        vector<vector<int>> fits(n);
        for (int i = 0; i < n; i++) {
            for (int j = 0; j < n; j++) {
                sums[i][j] = (long long)nums[i] + nums[j];
                if (isSquare(sums[i][j])) fits[i].push_back(j);
            }
        }
        vector<vector<long long>> ways(1 << n, vector<long long>(n, 0));
        for (int i = 0; i < n; i++) {
            ways[1 << i][i] = 1;
        }
        for (int used = 1; used < (1 << n); used++) {
            for (int last = 0; last < n; last++) {
                long long count = ways[used][last];
                if (count == 0) continue;
                for (int nxt : fits[last]) {
                    if (!((used >> nxt) & 1)) {
                        ways[used | (1 << nxt)][nxt] += count;
                    }
                }
            }
        }
        long long total = 0;
        for (int last = 0; last < n; last++) {
            total += ways[(1 << n) - 1][last];
        }
        long long answer = total;
        map<int, int> counts;
        for (int x : nums) counts[x]++;
        for (auto& entry : counts) {
            for (int f = 2; f <= entry.second; f++) answer /= f;
        }
        return (int)answer;
    }
};
