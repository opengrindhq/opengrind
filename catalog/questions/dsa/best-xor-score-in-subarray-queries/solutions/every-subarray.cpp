#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> maximumSubarrayXor(vector<int>& nums, vector<vector<int>>& queries) {
        vector<int> answer;
        for (size_t q = 0; q < queries.size(); q++) {
            int lo = queries[q][0], hi = queries[q][1];
            int best = 0;
            for (int start = lo; start <= hi; start++) {
                vector<int> scores;  // the score of every subarray that begins at start
                for (int end = start; end <= hi; end++) {
                    // Apply the rounds literally to this subarray until one number is left.
                    vector<int> values(nums.begin() + start, nums.begin() + end + 1);
                    while (values.size() > 1) {
                        for (size_t i = 0; i + 1 < values.size(); i++) {
                            values[i] ^= values[i + 1];
                        }
                        values.pop_back();
                    }
                    scores.push_back(values[0]);
                }
                best = max(best, *max_element(scores.begin(), scores.end()));
            }
            answer.push_back(best);
        }
        return answer;
    }
};
