#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    long long numberOfWeeks(vector<int>& milestones) {
        long long total = 0;
        long long largest = 0;
        for (int i = 0; i < (int)milestones.size(); i++) {
            long long count = milestones[i];
            total += count;
            largest = max(largest, count);
        }
        long long rest = total - largest;
        // Two weeks on the largest project need a week on another one between them,
        // so it gets at most rest + 1 weeks, next to the rest weeks of the others.
        long long mostApart = 2 * rest + 1;
        return min(total, mostApart);
    }
};
