#include <string>
using namespace std;

class Solution {
public:
    int minRotations(string s) {
        int n = s.size();
        for (int turns = 1; turns <= n; turns++) {
            int same = 0;  // letters that agree, counted from the front
            while (same < n && s[(same + turns) % n] == s[same]) same++;
            if (same == n) return turns;
        }
        return n;
    }
};
