#include <vector>
using namespace std;

class Solution {
public:
    vector<double> getCollisionTimes(vector<vector<int>>& cars) {
        int n = cars.size();
        vector<double> answer(n, -1.0);
        vector<int> stack;
        for (int i = n - 1; i >= 0; i--) {
            long long p = cars[i][0], s = cars[i][1];
            while (!stack.empty()) {
                int j = stack.back();
                long long pj = cars[j][0], sj = cars[j][1];
                if (s <= sj) {
                    stack.pop_back();
                    continue;
                }
                double t = (double)(pj - p) / (double)(s - sj);
                if (answer[j] < 0 || t <= answer[j]) break;
                stack.pop_back();
            }
            if (!stack.empty()) {
                int j = stack.back();
                answer[i] = (double)(cars[j][0] - p) / (double)(s - cars[j][1]);
            }
            stack.push_back(i);
        }
        return answer;
    }
};
