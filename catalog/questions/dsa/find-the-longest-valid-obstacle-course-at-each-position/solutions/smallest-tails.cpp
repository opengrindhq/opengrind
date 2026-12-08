#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> longestObstacleCourseAtEachPosition(vector<int>& obstacles) {
        // tails[L]: the smallest height that ends a course of length L + 1 seen so far.
        vector<int> tails, answer;
        for (int h : obstacles) {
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
