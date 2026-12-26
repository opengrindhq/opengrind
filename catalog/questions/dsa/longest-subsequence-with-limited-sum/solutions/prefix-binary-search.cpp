#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> answerQueries(vector<int>& nums, vector<int>& queries) {
        vector<int> ordered = nums;
        sort(ordered.begin(), ordered.end());
        vector<int> totals;  // totals[i] adds up the i + 1 smallest numbers
        int total = 0;       // at most 1000 numbers of 10^6 each, so 32 bits are enough
        for (int x : ordered) {
            total += x;
            totals.push_back(total);
        }

        vector<int> lengths;
        lengths.reserve(queries.size());
        for (int limit : queries) {
            // lo numbers surely fit, and more than hi surely don't.
            int lo = 0, hi = totals.size();
            while (lo < hi) {
                int mid = (lo + hi) / 2;
                int count = mid + 1;
                if (totals[mid] <= limit) lo = count;
                else hi = mid;
            }
            lengths.push_back(lo);
        }
        return lengths;
    }
};
