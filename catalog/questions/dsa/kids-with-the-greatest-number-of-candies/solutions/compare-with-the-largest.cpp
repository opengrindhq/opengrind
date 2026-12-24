#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<bool> kidsWithCandies(vector<int>& candies, int extraCandies) {
        int largest = 0;
        for (int count : candies) {
            largest = max(largest, count);
        }

        vector<bool> result;
        for (int count : candies) {
            int total = count + extraCandies;
            result.push_back(total >= largest);
        }
        return result;
    }
};
