#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    bool reorderedPowerOf2(int n) {
        string digits = to_string(n);
        vector<bool> used(digits.size(), false);
        string arrangement;
        return build(digits, used, arrangement);
    }

private:
    bool build(const string& digits, vector<bool>& used, string& arrangement) {
        if (arrangement.size() == digits.size()) {
            if (arrangement[0] == '0') return false;
            long long value = stoll(arrangement);
            long long rest = value & (value - 1);  // value with its lowest 1 bit taken away
            return rest == 0;
        }
        for (size_t i = 0; i < digits.size(); i++) {
            if (used[i]) continue;
            used[i] = true;
            arrangement.push_back(digits[i]);
            if (build(digits, used, arrangement)) return true;
            arrangement.pop_back();
            used[i] = false;
        }
        return false;
    }
};
