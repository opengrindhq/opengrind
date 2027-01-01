#include <string>
using namespace std;

class Solution {
public:
    long long countPatternMatches(long long low, long long high) {
        long long total = 0;
        for (long long x = low; x <= high; x++) {
            string text;
            for (long long rest = x; rest > 0; rest /= 2)
                text.insert(text.begin(), rest % 2 == 1 ? '1' : '0');
            if (text.find("101") != string::npos) total++;
        }
        return total;
    }
};
