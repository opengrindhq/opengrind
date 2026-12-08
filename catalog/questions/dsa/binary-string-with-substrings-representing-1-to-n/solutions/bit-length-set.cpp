#include <string>
#include <unordered_set>
using namespace std;

class Solution {
public:
    bool queryString(string s, int n) {
        int longest = 0;
        while ((1LL << longest) <= n) longest++;
        unordered_set<long long> found;
        for (int i = 0; i < (int)s.size(); i++) {
            if (s[i] != '1') continue;
            long long value = 0;
            for (int j = i; j < (int)s.size() && j - i < longest; j++) {
                value = value * 2 + (s[j] - '0');
                if (value > n) break;
                found.insert(value);
            }
        }
        return (long long)found.size() == n;
    }
};
