#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int countLongestIncreasing(vector<int>& nums) {
        vector<int> values(nums);
        sort(values.begin(), values.end());
        values.erase(unique(values.begin(), values.end()), values.end());
        int m = (int)values.size();
        vector<int> bestLen(m + 1, 0);
        vector<long long> bestCount(m + 1, 0);

        for (int x : nums) {
            int rank = (int)(lower_bound(values.begin(), values.end(), x) - values.begin()) + 1;
            int len = 0;
            long long cnt = 0;
            for (int i = rank - 1; i > 0; i -= i & -i) {
                if (bestLen[i] > len) {
                    len = bestLen[i];
                    cnt = bestCount[i];
                } else if (bestLen[i] == len) {
                    cnt += bestCount[i];
                }
            }
            int newLen = len == 0 ? 1 : len + 1;
            long long newCnt = len == 0 ? 1 : cnt;
            for (int i = rank; i <= m; i += i & -i) {
                if (newLen > bestLen[i]) {
                    bestLen[i] = newLen;
                    bestCount[i] = newCnt;
                } else if (newLen == bestLen[i]) {
                    bestCount[i] += newCnt;
                }
            }
        }

        int len = 0;
        long long cnt = 0;
        for (int i = m; i > 0; i -= i & -i) {
            if (bestLen[i] > len) {
                len = bestLen[i];
                cnt = bestCount[i];
            } else if (bestLen[i] == len) {
                cnt += bestCount[i];
            }
        }
        return (int)cnt;
    }
};
