#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
    int m = 0;
    // Block i covers the last (i & -i) of the ranks 1..i. It keeps the longest length there, and its ways.
    vector<int> bestLen;
    // Unsigned: a count the answer never uses may wrap around.
    vector<unsigned long long> bestCnt;

    // The longest length over ranks 1..i, and its ways.
    pair<int, unsigned long long> query(int i) {
        int length = 0;
        unsigned long long count = 0;
        for (; i > 0; i -= i & -i) {
            if (bestLen[i] > length) {
                length = bestLen[i];
                count = bestCnt[i];
            } else if (bestLen[i] == length) {
                count += bestCnt[i];
            }
        }
        return {length, count};
    }

    // Tell every block that covers rank i.
    void update(int i, int length, unsigned long long count) {
        for (; i <= m; i += i & -i) {
            if (length > bestLen[i]) {
                bestLen[i] = length;
                bestCnt[i] = count;
            } else if (length == bestLen[i]) {
                bestCnt[i] += count;
            }
        }
    }

public:
    int countLongestIncreasing(vector<int>& nums) {
        vector<int> values(nums);
        sort(values.begin(), values.end());
        values.erase(unique(values.begin(), values.end()), values.end());
        m = (int)values.size();
        bestLen.assign(m + 1, 0);
        bestCnt.assign(m + 1, 0);

        for (int x : nums) {
            int r = (int)(lower_bound(values.begin(), values.end(), x) - values.begin()) + 1;
            auto [prevLen, prevCnt] = query(r - 1);  // smaller values only
            int newLen = prevLen == 0 ? 1 : prevLen + 1;
            unsigned long long newCnt = prevLen == 0 ? 1 : prevCnt;
            update(r, newLen, newCnt);
        }
        return (int)query(m).second;
    }
};
