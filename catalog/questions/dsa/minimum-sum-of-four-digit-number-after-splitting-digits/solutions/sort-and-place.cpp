#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    int minimumSum(int num) {
        string digits = to_string(num);
        sort(digits.begin(), digits.end());
        // The two smallest digits take the tens places and the two largest take the units places.
        int tens = add(digits[0], digits[1]);
        int units = add(digits[2], digits[3]);
        int total = tens * 10 + units;
        return total;
    }

private:
    int add(char a, char b) {
        return (a - '0') + (b - '0');
    }
};
