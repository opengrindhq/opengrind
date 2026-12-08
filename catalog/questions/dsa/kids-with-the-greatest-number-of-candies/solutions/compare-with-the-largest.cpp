#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    vector<bool> kidsWithCandies(vector<int>& candies, int extraCandies) {
        int most = *max_element(candies.begin(), candies.end());
        vector<bool> result;
        for (int count : candies) {
            result.push_back(count + extraCandies >= most);
        }
        return result;
    }
};
