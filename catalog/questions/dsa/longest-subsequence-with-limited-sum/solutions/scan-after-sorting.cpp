#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> answerQueries(vector<int>& nums, vector<int>& queries) {
        vector<int> ordered = nums;
        sort(ordered.begin(), ordered.end());
        vector<int> lengths;
        lengths.reserve(queries.size());
        for (int limit : queries) {
            int total = 0;
            int count = 0;
            for (int x : ordered) {
                int nextTotal = total + x;
                if (nextTotal <= limit) {
                    total = nextTotal;
                    count++;
                } else {
                    break;  // every number after x is at least as large, so none of them fits
                }
            }
            lengths.push_back(count);
        }
        return lengths;
    }
};
