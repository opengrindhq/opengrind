#include <cstdlib>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> minOperations(string boxes) {
        int n = boxes.size();
        vector<int> balls;
        for (int j = 0; j < n; j++) {
            if (boxes[j] == '1') balls.push_back(j);
        }
        vector<int> answer;
        for (int i = 0; i < n; i++) {
            // How far each ball walks to reach box i.
            vector<int> walks;
            for (int j : balls) walks.push_back(abs(i - j));
            int cost = 0;
            for (int walk : walks) cost += walk;
            answer.push_back(cost);
        }
        return answer;
    }
};
