#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long minimalKSum(vector<int>& nums, int k) {
        vector<long long> values(nums.begin(), nums.end());
        sort(values.begin(), values.end());
        values.erase(unique(values.begin(), values.end()), values.end());

        long long total = 0, last = 0, need = k;
        for (long long x : values) {
            if (need == 0) break;
            // Free numbers between last and x: last + 1 up to x - 1.
            long long take = min(x - last - 1, need);
            if (take > 0) {
                total += (2 * last + take + 1) * take / 2;
                need -= take;
            }
            last = x;
        }
        // Whatever is still needed comes right after the largest value.
        total += (2 * last + need + 1) * need / 2;
        return total;
    }
};
