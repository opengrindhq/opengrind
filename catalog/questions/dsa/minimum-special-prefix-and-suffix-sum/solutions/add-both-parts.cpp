#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int minSpecialSum(vector<int>& arr) {
        int n = (int)arr.size();
        int best = INT_MAX;
        for (int i = 0; i < n; i++) {
            int first = 0;
            for (int j = 0; j <= i; j++) first += arr[j];
            int second = 0;
            // Starts at i, not i + 1: arr[i] is in both parts.
            for (int j = i; j < n; j++) second += arr[j];
            int special = first + second;
            best = min(best, special);
        }
        return best;
    }
};
