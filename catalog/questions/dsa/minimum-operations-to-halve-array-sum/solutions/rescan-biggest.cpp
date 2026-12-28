#include <vector>
using namespace std;

class Solution {
public:
    int halveArray(vector<int>& nums) {
        vector<double> values(nums.begin(), nums.end());
        double total = 0;
        for (int x : nums) total += x;
        double goal = total / 2;
        double removed = 0;
        int ops = 0;
        while (removed < goal) {
            int i = 0;
            for (int j = 1; j < (int)values.size(); j++) {
                if (values[j] > values[i]) i = j;  // the biggest number now, the first one on a tie
            }
            double biggest = values[i];
            double half = biggest / 2;  // one half leaves the sum, the other stays
            values[i] = half;
            removed += half;
            ops++;
        }
        return ops;
    }
};
