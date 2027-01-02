#include <string>
using namespace std;

class Solution {
public:
    int countSteppingNumbers(string low, string high) {
        const long long MOD = 1000000007LL;
        long long count = 0;
        for (int first = 1; first <= 9; first++) {
            long long found = grow(to_string(first), low, high);
            count = (count + found) % MOD;
        }
        return (int)count;
    }

private:
    // How many stepping numbers in the range begin with number, itself included.
    long long grow(const string& number, const string& low, const string& high) {
        if (isAbove(number, high)) return 0;  // adding digits only makes it larger
        long long found = isAbove(low, number) ? 0 : 1;
        int last = number.back() - '0';
        if (last > 0) found += grow(number + to_string(last - 1), low, high);
        if (last < 9) found += grow(number + to_string(last + 1), low, high);
        return found;
    }

    // Neither has a leading zero, so the longer one is larger.
    bool isAbove(const string& a, const string& b) {
        if (a.size() != b.size()) return a.size() > b.size();
        return a > b;
    }
};
