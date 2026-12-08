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
            long long down = n - low * low;
            long long up = high * high - n;
            if (down <= up) {
                result.push_back({(int)(low * low), (int)down});
            } else {
                result.push_back({(int)(high * high), (int)up});
            }
        }
        return result;
    }
};
