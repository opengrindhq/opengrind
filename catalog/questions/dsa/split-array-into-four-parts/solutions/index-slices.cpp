#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> splitIntoFourParts(vector<int>& nums) {
        int n = nums.size();
        int size = n / 4;
        auto cut = [&](int from, int to) { return vector<int>(nums.begin() + from, nums.begin() + to); };
        return {cut(0, size), cut(size, 2 * size), cut(2 * size, 3 * size), cut(3 * size, n)};
    }
};
