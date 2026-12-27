#include <vector>
using namespace std;

class Solution {
public:
    vector<int> secondGreaterElement(vector<int>& nums) {
        int n = nums.size();
        vector<int> answer(n, -1);
        vector<int> waitingFirst, waitingSecond, moved;
        for (int i = 0; i < n; i++) {
            int x = nums[i];
            while (!waitingSecond.empty() && nums[waitingSecond.back()] < x) {
                int j = waitingSecond.back();
                waitingSecond.pop_back();
                answer[j] = x;
            }
            moved.clear();
            while (!waitingFirst.empty() && nums[waitingFirst.back()] < x) {
                moved.push_back(waitingFirst.back());
                waitingFirst.pop_back();
            }
            for (int k = (int)moved.size() - 1; k >= 0; k--) {
                waitingSecond.push_back(moved[k]);
            }
            waitingFirst.push_back(i);
        }
        return answer;
    }
};
