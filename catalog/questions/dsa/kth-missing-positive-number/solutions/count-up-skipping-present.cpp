#include <unordered_set>
#include <vector>
using namespace std;

class Solution {
public:
    int findKthPositive(vector<int>& arr, int k) {
        unordered_set<int> present(arr.begin(), arr.end());
        int candidate = 0, missing = 0;
        while (true) {
            candidate++;
            if (!present.count(candidate)) {
                missing++;
                if (missing == k) {
                    return candidate;
                }
            }
        }
    }
};
