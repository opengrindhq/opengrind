#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maximumGroups(vector<int>& grades) {
        vector<int> order = grades;
        sort(order.begin(), order.end());
        vector<long long> totals;  // one total for each group built
        size_t first = 0;
        size_t size = 1;
        while (first < order.size()) {
            size_t end = min(first + size, order.size());
            long long total = 0;
            for (size_t i = first; i < end; i++) total += order[i];
            if (end - first == size) {
                totals.push_back(total);
            } else {
                // Too few students for a bigger group: they join the last one.
                totals.back() += total;
            }
            first += size;
            size++;
        }
        return (int)totals.size();
    }
};
