#include <algorithm>
#include <unordered_map>
#include <vector>
using namespace std;

class Solution {
public:
    int destroyTargets(vector<int>& nums, int space) {
        // Targets reached by one seed all leave the same remainder when divided by the step size.
        unordered_map<long long, int> size;
        for (int v : nums) size[v % space]++;
        int largest = 0;
        for (auto& entry : size) largest = max(largest, entry.second);
        // Only the smallest target in a largest group reaches the whole group.
        int answer = -1;
        for (int v : nums) {
            if (size[v % space] == largest && (answer == -1 || v < answer)) answer = v;
        }
        return answer;
    }
};
