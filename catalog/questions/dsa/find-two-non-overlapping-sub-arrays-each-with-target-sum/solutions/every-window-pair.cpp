#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int minSumOfLengths(vector<int>& arr, int target) {
        vector<pair<int, int>> windows;
        int n = arr.size();
        for (int start = 0; start < n; start++) {
            int total = 0;
            for (int end = start; end < n; end++) {
                total += arr[end];
                if (total == target) windows.push_back({start, end});
                if (total >= target) break;
            }
        }
        int best = -1;
        for (size_t i = 0; i < windows.size(); i++) {
            for (size_t j = i + 1; j < windows.size(); j++) {
                pair<int, int> first = windows[i], second = windows[j];
                if (first.second < second.first || second.second < first.first) {
                    int length = (first.second - first.first + 1) + (second.second - second.first + 1);
                    if (best == -1 || length < best) best = length;
                }
            }
        }
        return best;
    }
};
