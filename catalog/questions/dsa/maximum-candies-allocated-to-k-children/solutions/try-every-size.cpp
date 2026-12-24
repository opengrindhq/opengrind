#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int maximumCandies(vector<int>& candies, long long k) {
        // From the largest pile down: the first size that feeds k children is the largest that does.
        for (int size = *max_element(candies.begin(), candies.end()); size > 0; size--) {
            long long shares = 0;
            for (int c : candies) shares += c / size;
            if (shares >= k) return size;
        }
        return 0;
    }
};
