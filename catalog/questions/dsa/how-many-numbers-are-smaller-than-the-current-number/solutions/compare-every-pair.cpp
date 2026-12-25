#include <vector>
using namespace std;

class Solution {
public:
    vector<int> smallerNumbersThanCurrent(vector<int>& nums) {
        vector<int> answer;
        for (int x : nums) {
            int smaller = 0;
            for (int y : nums) {
                if (y < x) {
                    smaller++;
                }
            }
            answer.push_back(smaller);
        }
        return answer;
    }
};
