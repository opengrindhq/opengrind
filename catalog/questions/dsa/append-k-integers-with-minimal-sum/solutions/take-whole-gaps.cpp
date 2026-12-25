#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long minimalKSum(vector<int>& nums, int k) {
        vector<long long> values(nums.begin(), nums.end());
        sort(values.begin(), values.end());
        values.erase(unique(values.begin(), values.end()), values.end());

        long long total = 0, need = k;
        long long last = 0;  // the last listed value passed so far
        for (long long x : values) {
            if (need == 0) break;
            // The gap before x holds the free numbers last + 1 up to x - 1.
            long long take = min(x - last - 1, need);
            if (take > 0) {
                // Lowest plus highest number appended, times how many, halved.
                long long added = (2 * last + take + 1) * take / 2;
                total += added;
                need -= take;
            }
            last = x;
        }
        // Every number after the last value passed is free.
        long long added = (2 * last + need + 1) * need / 2;
        total += added;
        long long answer = total;
        return answer;
    }
};
