#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> minOperations(string boxes) {
        int n = boxes.size();
        int total = 0;
        // Cost for box 0: a ball in box j walks j steps.
        int cost = 0;
        for (int j = 0; j < n; j++) {
            if (boxes[j] == '1') {
                total++;
                cost += j;
            }
        }
        vector<int> answer;
        answer.push_back(cost);
        int left = 0;  // balls behind the target
        for (int i = 1; i < n; i++) {
            if (boxes[i - 1] == '1') left++;
            int right = total - left;  // balls at box i or ahead of it
            // The target moved from box i - 1 to box i: one more step for each left ball, one fewer for each right ball.
            int change = left - right;
            cost += change;
            answer.push_back(cost);
        }
        return answer;
    }
};
