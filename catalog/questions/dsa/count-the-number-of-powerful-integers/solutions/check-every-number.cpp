#include <string>
using namespace std;

class Solution {
public:
    long long numberOfPowerfulInt(long long start, long long finish, int limit, string s) {
        long long count = 0;
        for (long long x = start; x <= finish; x++) {
            string text = to_string(x);
            bool powerful = text.size() >= s.size() && text.compare(text.size() - s.size(), s.size(), s) == 0;
            for (char ch : text) {
                if (ch - '0' > limit) {
                    powerful = false;
                }
            }
            if (powerful) {
                count += 1;
            }
        }
        return count;
    }
};
