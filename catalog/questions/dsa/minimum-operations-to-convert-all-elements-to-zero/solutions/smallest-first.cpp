#include <algorithm>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int minOperations(vector<int>& nums) {
        vector<int> row = nums;
        int ops = 0;
        vector<pair<int, int>> stretches = {{0, (int)row.size() - 1}};
        for (size_t k = 0; k < stretches.size(); k++) {  // the list grows as stretches are split
            int first = stretches[k].first, last = stretches[k].second;
            int low = *min_element(row.begin() + first, row.begin() + last + 1);
            if (low > 0) ops++;
            int begin = first;
            for (int i = first; i <= last; i++) {
                if (row[i] == low) {
                    row[i] = 0;
                    if (begin < i) stretches.push_back({begin, i - 1});
                    begin = i + 1;
                }
            }
            if (begin <= last) stretches.push_back({begin, last});
        }
        return ops;
    }
};
