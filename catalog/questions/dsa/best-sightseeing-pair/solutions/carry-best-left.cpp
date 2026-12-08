#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxScoreSightseeingPair(vector<int>& values) {
        int bestLeft = max(values[0], values[1] + 1);
        int answer = values[0] + values[1] - 1;
        for (int j = 2; j < (int)values.size(); j++) {
            answer = max(answer, bestLeft + values[j] - j);
            bestLeft = max(bestLeft, values[j] + j);
        }
        return answer;
    }
};
