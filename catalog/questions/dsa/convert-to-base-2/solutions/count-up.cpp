#include <algorithm>
#include <string>
using namespace std;

class Solution {
public:
    string baseNeg2(int n) {
        long long tried = 0;
        while (true) {
            string text = binary(tried);
            long long value = 0;
            long long place = 1;
            for (int i = (int)text.size() - 1; i >= 0; i--) {
                if (text[i] == '1') value += place;
                place *= -2;
            }
            if (value == n) return text;
            tried++;
        }
    }

private:
    string binary(long long number) {
        if (number == 0) return "0";
        string text;
        while (number > 0) {
            text += char('0' + number % 2);
            number /= 2;
        }
        reverse(text.begin(), text.end());
        return text;
    }
};
