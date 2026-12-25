#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maxScoreSightseeingPair(vector<int>& values) {
        // The first two spots make the first pair. Carry the one with the larger rating plus position.
        int bestLeft = max(values[0], values[1] + 1);
        int answer = values[0] + values[1] - 1;
        for (int j = 2; j < (int)values.size(); j++) {
            int brings = bestLeft - j; // what the carried spot still adds here: its rating minus the steps
            int score = brings + values[j];
            answer = max(answer, score);
            int leftPart = values[j] + j;
            bestLeft = max(bestLeft, leftPart); // only after scoring, so no spot pairs with itself
        }
        return answer;
    }
};
