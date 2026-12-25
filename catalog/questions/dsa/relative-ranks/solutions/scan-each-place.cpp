#include <algorithm>
#include <numeric>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<string> findRelativeRanks(vector<int>& score) {
        int n = (int)score.size();
        const string medals[3] = {"Gold Medal", "Silver Medal", "Bronze Medal"};
        vector<int> remaining(n);  // the athletes with no label yet
        iota(remaining.begin(), remaining.end(), 0);
        vector<string> answer(n);
        for (int place = 1; place <= n; place++) {
            auto it = max_element(remaining.begin(), remaining.end(),
                                  [&](int a, int b) { return score[a] < score[b]; });
            int best = *it;
            remaining.erase(it);
            answer[best] = place <= 3 ? medals[place - 1] : to_string(place);
        }
        return answer;
    }
};
