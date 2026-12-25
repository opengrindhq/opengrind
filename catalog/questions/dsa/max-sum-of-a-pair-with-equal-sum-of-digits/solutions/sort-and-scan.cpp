#include <algorithm>
#include <functional>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int maximumSum(vector<int>& nums) {
        vector<int> ordered = nums;
        sort(ordered.begin(), ordered.end(), greater<int>());
        unordered_map<int, int> firstOfSum;
        int answer = -1;
        for (int x : ordered) {
            int s = 0;
            for (int v = x; v > 0; v /= 10) s += v % 10;
            if (firstOfSum.count(s)) {
                int largest = firstOfSum[s];  // the first number seen with this sum is its largest
                int total = largest + x;
                answer = max(answer, total);
            } else {
                firstOfSum[s] = x;
            }
        }
        return answer;
    }
};
