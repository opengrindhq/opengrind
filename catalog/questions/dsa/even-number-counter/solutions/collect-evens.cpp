#include <vector>
using namespace std;

class Solution {
public:
    int countEvens(vector<int>& nums) {
        vector<int> evens;
        for (int x : nums) {
            if (x % 2 == 0) evens.push_back(x);
        }
        return (int)evens.size();
    }
};
