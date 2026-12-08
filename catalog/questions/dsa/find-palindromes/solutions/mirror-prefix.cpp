#include <algorithm>
#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    vector<int> findPalindromes(int n) {
        vector<int> result;
        int maxLength = (int)to_string(n).size();
        for (int length = 1; length <= maxLength; length++) {
            int half = (length + 1) / 2;
            long long low = 1;
            for (int i = 1; i < half; i++) low *= 10;
            long long high = low * 10;
            for (long long prefix = low; prefix < high; prefix++) {
                string digits = to_string(prefix);
                string tail = digits;
                // An odd length shares its middle digit, so that digit is not mirrored.
                if (length % 2 == 1) tail.pop_back();
                reverse(tail.begin(), tail.end());
                long long value = stoll(digits + tail);
                if (value > n) break;
                result.push_back((int)value);
            }
        }
        return result;
    }
};
