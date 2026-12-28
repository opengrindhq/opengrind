#include <string>
using namespace std;

class Solution {
public:
    int lengthAfterTransformations(string s, int t) {
        const long long MOD = 1000000007LL;
        string now = s;
        long long size = 0;
        for (int step = 1; step <= t; step++) {
            string after;
            size = 0;
            for (size_t i = 0; i < now.size(); i++) {
                char letter = now[i];
                if (letter == 'z') {
                    after += 'a';
                    after += 'b';
                } else {
                    after += (char)(letter + 1);
                }
                size = after.size();
            }
            // Every letter changed at once, so the new string replaces the old one whole.
            now = after;
        }
        return (int)(size % MOD);
    }
};
