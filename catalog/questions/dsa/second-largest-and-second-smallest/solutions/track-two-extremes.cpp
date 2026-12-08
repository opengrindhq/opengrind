#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> secondLargestAndSmallest(vector<int>& a) {
        int low1 = INT_MAX, low2 = INT_MAX, high1 = -1, high2 = -1;
        for (int x : a) {
            if (x < low1) { low2 = low1; low1 = x; }
            else if (x < low2) low2 = x;
            if (x > high1) { high2 = high1; high1 = x; }
            else if (x > high2) high2 = x;
        }
        return {high2, low2};
    }
};
