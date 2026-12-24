#include <climits>
#include <string>
#include <vector>
using namespace std;

class Solution {
    void build(const string& digits, vector<bool>& used, int placed, long long value, vector<long long>& made) {
        if (placed == (int)digits.size()) {
            made.push_back(value);
            return;
        }
        for (int k = 0; k < (int)digits.size(); k++) {
            if (used[k]) continue;
            used[k] = true;
            build(digits, used, placed + 1, value * 10 + (digits[k] - '0'), made);
            used[k] = false;
        }
    }

public:
    int nextGreaterElement(int n) {
        const long long limit = INT_MAX;
        string digits = to_string(n);
        vector<bool> used(digits.size(), false);
        vector<long long> made;
        build(digits, used, 0, 0, made);
        long long best = -1;
        for (long long value : made) {
            if (value > n && (best == -1 || value < best)) best = value;
        }
        if (best == -1 || best > limit) return -1;
        return (int)best;
    }
};
