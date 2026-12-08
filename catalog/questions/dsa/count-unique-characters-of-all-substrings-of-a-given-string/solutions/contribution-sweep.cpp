#include <string>
#include <utility>
#include <vector>
using namespace std;

class Solution {
public:
    int uniqueLetterString(string s) {
        // last[c] holds the positions of the two most recent copies of letter c, newest first.
        vector<pair<long long, long long>> last(26, make_pair(-1LL, -1LL));
        long long running = 0, total = 0;
        for (long long i = 0; i < (long long)s.size(); i++) {
            int c = s[i] - 'A';
            long long p1 = last[c].first, p2 = last[c].second;
            running += (i - p1) - (p1 - p2);
            total += running;
            last[c] = make_pair(i, p1);
        }
        return (int)total;
    }
};
