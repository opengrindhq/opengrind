#include <vector>
using namespace std;

class Solution {
public:
    vector<int> minInterval(vector<vector<int>>& intervals, vector<int>& queries) {
        vector<int> answers;
        for (int q : queries) {
            int best = -1;
            for (const vector<int>& interval : intervals) {
                int left = interval[0], right = interval[1];
                if (left <= q && q <= right) {
                    int size = right - left + 1;
                    if (best == -1 || size < best) best = size;
                }
            }
            answers.push_back(best);
        }
        return answers;
    }
};
