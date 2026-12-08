#include <string>
using namespace std;

class Solution {
public:
    int punishmentNumber(int n) {
        int total = 0;
        for (int i = 1; i <= n; i++) {
            if (canSplit(to_string(i * i), i, 0, 0)) total += i * i;
        }
        return total;
    }

private:
    bool canSplit(const string& digits, int target, size_t start, int running) {
        if (start == digits.size()) return running == target;
        int piece = 0;
        for (size_t end = start; end < digits.size(); end++) {
            piece = piece * 10 + (digits[end] - '0');
            // Digits only make a piece bigger, so once the total passes the target, a longer piece can't fix it.
            if (running + piece > target) break;
            if (canSplit(digits, target, end + 1, running + piece)) return true;
        }
        return false;
    }
};
