#include <vector>
using namespace std;

class Solution {
public:
    bool canThreePartsEqualSum(vector<int>& arr) {
        long long total = 0;
        for (int x : arr) total += x;
        if (total % 3 != 0) return false;
        long long target = total / 3;
        long long running = 0;
        int cuts = 0;
        // The last element is never a cut: the third part must be non-empty.
        for (size_t i = 0; i + 1 < arr.size(); i++) {
            running += arr[i];
            if (running == target) {
                cuts++;
                running = 0;
            }
        }
        return cuts >= 2;
    }
};
