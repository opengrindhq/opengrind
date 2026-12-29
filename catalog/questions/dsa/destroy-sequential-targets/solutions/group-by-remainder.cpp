#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int destroyTargets(vector<int>& nums, int space) {
        // Targets reached by one seed all leave the same remainder when divided by the step size.
        unordered_map<int, int> size;
        for (int v : nums) {
            int r = v % space;
            int count = size[r] + 1;
            size[r] = count;
        }
        int largest = 0;
        for (auto& entry : size) largest = max(largest, entry.second);
        // Only the smallest value in a largest group reaches the whole group.
        int answer = -1;
        for (int v : nums) {
            int r = v % space;
            int count = size[r];
            if (count == largest && (answer == -1 || v < answer)) answer = v;
        }
        return answer;
    }
};
