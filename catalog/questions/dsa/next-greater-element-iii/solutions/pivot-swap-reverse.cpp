#include <algorithm>
#include <climits>
#include <string>
using namespace std;

class Solution {
    // Turns the digits into their next larger arrangement. False when there is none.
    bool stepUp(string& digits) {
        int last = (int)digits.size() - 1;
        int tail = last;  // everything from tail on never rises: its largest order
        int i = tail - 1;
        while (i >= 0 && digits[i] >= digits[tail]) {
            tail = i;
            i--;
        }
        if (i < 0) return false;
        // The tail never rises, so the first larger digit from the right is the smallest larger one.
        int j = last;
        while (digits[j] <= digits[i]) j--;
        swap(digits[i], digits[j]);
        reverse(digits.begin() + tail, digits.end());
        return true;
    }

public:
    int nextGreaterElement(int n) {
        const long long limit = INT_MAX;
        string number = to_string(n);
        if (!stepUp(number)) return -1;
        long long result = stoll(number);  // ten digits can pass the 32-bit limit
        return result <= limit ? (int)result : -1;
    }
};
