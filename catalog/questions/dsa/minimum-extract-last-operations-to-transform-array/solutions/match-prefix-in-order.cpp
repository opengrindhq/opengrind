#include <algorithm>
#include <vector>
using namespace std;

class Solution {
public:
    int minExtractOperations(vector<int>& current, vector<int>& desired) {
        if (current.size() != desired.size()) return -1;
        vector<int> a = current, b = desired;
        sort(a.begin(), a.end());
        sort(b.begin(), b.end());
        if (a != b) return -1;
        size_t kept = 0;
        for (int value : desired) {
            if (kept < current.size() && value == current[kept]) kept++;
        }
        return (int)(current.size() - kept);
    }
};
