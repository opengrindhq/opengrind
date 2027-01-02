#include <functional>
#include <queue>
#include <vector>
using namespace std;

class Solution {
public:
    int minOperations(vector<int>& nums) {
        priority_queue<int, vector<int>, greater<int>> negatives;
        long long total = 0;
        int count = 0;
        for (int x : nums) {
            total += x;
            if (x < 0) negatives.push(x);
            while (total < 0) {
                int lowest = negatives.top();  // the most negative number passed so far
                negatives.pop();
                total -= lowest;
                count++;
            }
        }
        return count;
    }
};
