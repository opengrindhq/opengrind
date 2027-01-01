#include <cmath>
#include <vector>
using namespace std;

class Solution {
public:
    vector<vector<int>> closestSquares(vector<int>& numbers) {
        vector<vector<int>> result;
        for (int n : numbers) {
            long long low = (long long)sqrt((double)n);
            while (low * low > n) low--;
            while ((low + 1) * (low + 1) <= n) low++;
            long long high = low + 1;
            long long below = low * low;
            long long above = high * high;
            long long down = n - below;
            long long up = above - n;
            if (down <= up) {
                result.push_back({(int)below, (int)down});
            } else {
                result.push_back({(int)above, (int)up});
            }
        }
        return result;
    }
};
