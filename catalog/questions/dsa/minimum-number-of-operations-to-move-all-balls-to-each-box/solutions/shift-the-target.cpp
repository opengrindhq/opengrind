#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> minOperations(string boxes) {
        int n = boxes.size();
        int total = 0;
        int startCost = 0;
        for (int i = 0; i < n; i++) {
            if (boxes[i] == '1') {
                total++;
                startCost += i;
            }
        }
        vector<int> answer;
        answer.push_back(startCost);
        int left = 0;
        for (int i = 1; i < n; i++) {
            if (boxes[i - 1] == '1') left++;
            int right = total - left;
            answer.push_back(answer.back() + left - right);
        }
        return answer;
    }
};
