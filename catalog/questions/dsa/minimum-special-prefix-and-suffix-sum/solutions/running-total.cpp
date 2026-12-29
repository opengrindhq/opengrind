#include <algorithm>
#include <climits>
#include <vector>
using namespace std;

class Solution {
public:
    int minSpecialSum(vector<int>& arr) {
        int total = 0;
        for (int x : arr) total += x;
        int first = 0;
        int best = INT_MAX;
        for (int i = 0; i < (int)arr.size(); i++) {
            int x = arr[i];
            // first still holds the sum before i, so the rest of the total is the part from i onward.
            int second = total - first;
            first += x;
            int special = first + second;
            best = min(best, special);
        }
        return best;
    }
};
