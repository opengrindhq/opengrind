#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    long long calculateScore(string s) {
        vector<bool> marked(s.size(), false);
        long long total = 0;
        for (int i = 0; i < (int)s.size(); i++) {
            int letter = s[i] - 'a';
            int mirror = 25 - letter;
            int j = i - 1;
            while (j >= 0 && (marked[j] || s[j] - 'a' != mirror)) {
                j--;
            }
            if (j >= 0) {
                int distance = i - j;
                marked[i] = true;
                marked[j] = true;
                total += distance;
            }
        }
        return total;
    }
};
