#include <string>
#include <vector>
using namespace std;

class Solution {
public:
    long long calculateScore(string s) {
        vector<vector<int>> waiting(26);
        long long total = 0;
        for (int i = 0; i < (int)s.size(); i++) {
            int letter = s[i] - 'a';
            int mirror = 25 - letter;
            if (!waiting[mirror].empty()) {
                int j = waiting[mirror].back();
                waiting[mirror].pop_back();
                int distance = i - j;
                total += distance;
            } else {
                waiting[letter].push_back(i);
            }
        }
        return total;
    }
};
