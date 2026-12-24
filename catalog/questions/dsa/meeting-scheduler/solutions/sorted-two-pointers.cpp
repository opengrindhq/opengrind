#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> meetingScheduler(vector<vector<int>>& slots1, vector<vector<int>>& slots2, int duration) {
        sort(slots1.begin(), slots1.end());
        sort(slots2.begin(), slots2.end());
        size_t i = 0, j = 0;
        while (i < slots1.size() && j < slots2.size()) {
            const vector<int>& first = slots1[i];
            const vector<int>& second = slots2[j];
            int start = max(first[0], second[0]);  // the later start
            int end = min(first[1], second[1]);    // the earlier end
            int length = end - start;
            if (length >= duration) {
                vector<int> meeting = {start, start + duration};
                return meeting;
            }
            // The slot that ends first is over before any later slot of the other person starts.
            if (first[1] < second[1]) {
                i++;
            } else {
                j++;
            }
        }
        return {};
    }
};
