#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> sortedSquares(vector<int>& nums) {
        vector<int> squares;
        for (int num : nums) {
            int square = num * num;
            squares.push_back(square);
        }
        vector<int> result = squares;
        sort(result.begin(), result.end());
        return result;
    }
};
