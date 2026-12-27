#include <vector>
using namespace std;

class Solution {
public:
    vector<double> getCollisionTimes(vector<vector<int>>& cars) {
        int n = cars.size();
        vector<double> answer(n, -1.0);
        vector<int> stack;  // cars ahead still worth asking, nearest on top
        for (int i = n - 1; i >= 0; i--) {
            int position = cars[i][0], speed = cars[i][1];
            while (!stack.empty()) {
                int j = stack.back();
                int gap = cars[j][0] - position;
                int faster = speed - cars[j][1];
                if (faster > 0) {
                    double t = (double)gap / faster;
                    if (answer[j] < 0 || t <= answer[j]) {
                        answer[i] = t;
                        break;
                    }
                }
                // Car i never reaches car j, or car j has joined another car by then.
                stack.pop_back();
            }
            stack.push_back(i);
        }
        return answer;
    }
};
