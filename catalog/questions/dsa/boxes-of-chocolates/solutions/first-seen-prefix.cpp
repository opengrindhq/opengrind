#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int maxEqualShare(vector<int>& boxes, int k) {
        unordered_map<int, long long> first;  // leftover -> the first running total that left it
        first[0] = 0;
        long long total = 0;
        long long best = -1;  // the largest total of a run that divides evenly
        for (int x : boxes) {
            total += x;
            int leftover = (int)(total % k);
            auto found = first.find(leftover);
            long long before = found == first.end() ? -1 : found->second;
            if (before >= 0) {
                long long held = total - before;  // what the run between the two totals holds
                best = max(best, held);
            } else {
                first[leftover] = total;
            }
        }
        return best >= 0 ? (int)(best / k) : -1;
    }
};
