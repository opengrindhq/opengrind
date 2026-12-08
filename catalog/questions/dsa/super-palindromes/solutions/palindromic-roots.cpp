#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
    static bool isPalindrome(long long v) {
        string s = to_string(v);
        return s == string(s.rbegin(), s.rend());
    }

    // Every palindrome up to the limit, sorted. Each one is a first half mirrored, in even or odd length.
    static vector<long long> palindromesUpTo(long long limit) {
        vector<long long> found;
        for (long long half = 1; half < 100000; half++) {
            string s = to_string(half);
            string reversed(s.rbegin(), s.rend());
            long long even = stoll(s + reversed);
            long long odd = stoll(s + string(reversed.begin() + 1, reversed.end()));
            if (even <= limit) found.push_back(even);
            if (odd <= limit) found.push_back(odd);
        }
        sort(found.begin(), found.end());
        return found;
    }

public:
    int superpalindromesInRange(string left, string right) {
        long long low = stoll(left), high = stoll(right);
        int count = 0;
        // A root with 9 digits or fewer is enough: its square has at most 18 digits.
        for (long long root : palindromesUpTo(1000000000LL)) {
            long long square = root * root;
            if (square > high) break;
            if (square >= low && isPalindrome(square)) count++;
        }
        return count;
    }
};
