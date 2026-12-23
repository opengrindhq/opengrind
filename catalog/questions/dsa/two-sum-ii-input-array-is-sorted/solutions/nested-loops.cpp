#include <vector>
using namespace std;

class Solution {
public:
    vector<int> twoSum(vector<int>& numbers, int target) {
        int n = (int)numbers.size();
        for (int i = 0; i < n; i++) {
            for (int j = i + 1; j < n; j++) {
                int total = numbers[i] + numbers[j];
                if (total == target) {
                    return {i + 1, j + 1};
                }
            }
        }
        return {};
    }
};
