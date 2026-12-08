#include <algorithm>
#include <numeric>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> findRelativeRanks(vector<int>& score) {
        int n = (int)score.size();
        // Each athlete's index goes with the score, so the labels can be written back to the right entry.
        vector<int> order(n);
        iota(order.begin(), order.end(), 0);
        sort(order.begin(), order.end(), [&](int a, int b) { return score[a] > score[b]; });
        const string medals[3] = {"Gold Medal", "Silver Medal", "Bronze Medal"};
        vector<string> answer(n);
        for (int place = 1; place <= n; place++) {
            int i = order[place - 1];
            answer[i] = place <= 3 ? medals[place - 1] : to_string(place);
        }
        return answer;
    }
};
