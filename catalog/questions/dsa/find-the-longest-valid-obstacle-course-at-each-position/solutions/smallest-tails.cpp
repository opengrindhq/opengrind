#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> longestObstacleCourseAtEachPosition(vector<int>& obstacles) {
        // tails[k]: the lowest height that can end a course of length k + 1.
        vector<int> tails, answer;
        for (int h : obstacles) {
            // pos: the first kept height taller than h. Heights equal to h are passed: h can follow them.
            int pos = upper_bound(tails.begin(), tails.end(), h) - tails.begin();
            if (pos == (int)tails.size()) {
                tails.push_back(h);
            } else {
                tails[pos] = h;
            }
            answer.push_back(pos + 1);
        }
        return answer;
    }
};
