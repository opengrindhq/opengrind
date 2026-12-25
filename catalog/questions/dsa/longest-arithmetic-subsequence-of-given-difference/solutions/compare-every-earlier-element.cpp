#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int longestSubsequence(vector<int>& arr, int difference) {
        // bestEndingAt[i] is the longest chain that ends at position i.
        vector<int> bestEndingAt;
        for (int i = 0; i < (int)arr.size(); i++) {
            int wanted = arr[i] - difference;
            int before = 0;
            for (int j = 0; j < i; j++) {
                if (arr[j] == wanted) {
                    before = max(before, bestEndingAt[j]);
                }
            }
            bestEndingAt.push_back(before + 1);
        }
        return *max_element(bestEndingAt.begin(), bestEndingAt.end());
    }
};
