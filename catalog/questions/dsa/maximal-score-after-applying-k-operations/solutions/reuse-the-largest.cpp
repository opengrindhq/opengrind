#include <vector>
#include <queue>
using namespace std;

class Solution {
public:
    long long maxKelements(vector<int>& nums, int k) {
        priority_queue<int> heap(nums.begin(), nums.end());
        long long score = 0;
        for (int move = 0; move < k; move++) {
            int largest = heap.top();
            heap.pop();
            score += largest;
            int reduced = (largest + 2) / 3;  // a third, rounded up
            heap.push(reduced);
        }
        return score;
    }
};
