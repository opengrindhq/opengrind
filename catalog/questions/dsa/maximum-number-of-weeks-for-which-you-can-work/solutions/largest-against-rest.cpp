#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long numberOfWeeks(vector<int>& milestones) {
        long long total = 0, largest = 0;
        for (int x : milestones) {
            total += x;
            largest = max(largest, (long long)x);
        }
        long long rest = total - largest;
        return min(total, 2 * rest + 1);
    }
};
