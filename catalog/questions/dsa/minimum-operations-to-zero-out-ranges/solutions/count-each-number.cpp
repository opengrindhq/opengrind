#include <vector>
using namespace std;

class Solution {
public:
    long long minOperations(vector<vector<int>>& queries) {
        long long answer = 0;
        for (auto& q : queries) {
            long long divisions = 0;
            for (int x = q[0]; x <= q[1]; x++) {
                int y = x;
                while (y > 0) {
                    y /= 4;
                    divisions++;
                }
            }
            long long operations = (divisions + 1) / 2;  // two divisions each, an odd one alone
            answer += operations;
        }
        return answer;
    }
};
